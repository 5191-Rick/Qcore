using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using NodaTime;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using QCore.QM.DTO.DataModel;
using QCore.QM.Common.Exceptions;
using QCore.QM.Common.Helper;
using PhoneNumbers;
using QCore.QM.DTO.ServicePoint;
using Serilog;

namespace QCore.QM.DAL.Implementation
{
    public class OtpMgr : IOtpMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<OtpMgr> _logger;
        private readonly INodaClock _clock;
        private readonly IConfiguration _configuration;
        private readonly ISmsMgr _smsMgr;
        private readonly IPhoneNumberMgr _phoneNumberMgr;


        private readonly int _prefixLength = 3;
        private readonly int _otpLength = 6;
        private readonly int _otpMinsToExpiry = 5;
        private readonly int _otpMaxTries = 3;

        public OtpMgr(QCoreContext context, ILogger<OtpMgr> logger, IConfiguration configuration, INodaClock clock, ISmsMgr smsMgr, IPhoneNumberMgr phoneNumberMgr)
        {
            _context = context;
            _logger = logger;
            _clock = clock;
            _configuration = configuration;
            _smsMgr = smsMgr;
            _phoneNumberMgr = phoneNumberMgr;
        }

        public async Task<OTP> CreateOtpAsync(string contact, OtpPurposeEnum purpose)
        {
            if (!_phoneNumberMgr.IsSingaporeMobileNumber(contact))
            {
                throw new ArgumentException("Invalid Mobile Number", nameof(contact));
            }

            string internationalPhoneNumber = _phoneNumberMgr.GetE164InternationalPhoneNumberFromSG(contact);

            var newOtp = new OTP
            {
                Value = GenerateOtp(),
                Prefix = GeneratePrefix(),
                CreateTimestampUTC = _clock.Now,
                ExpiryTimestampUTC = _clock.Now.PlusMinutes(_otpMinsToExpiry),
                Contact =  internationalPhoneNumber,
                Tries = 0,
                SuccessTimestampUTC = null,
                IsSuccessful = false,
                IsInvalidated = false,
                OtpPurposeId = (int)purpose
            };

            await SendNotificationForOTPAsync(newOtp);

            var entity = await _context.Otps.AddAsync(newOtp);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public async Task<OTP?> GetOtpAsync(Guid guid)
        {
            var entity = await _context.Otps
                                        .Include(o => o.OtpPurpose)
                                        .AsTracking()
                                        .Where(o => o.Guid == guid).FirstOrDefaultAsync();

            return entity;
        }

        public async Task<bool> VerifyOtpAsync(Guid guid, string otpToVerify)
        {
            var otpEntity = await GetOtpAsync(guid);

            if (otpEntity == null)
            {
                return false;
            }

            if (otpEntity.IsInvalidated || otpEntity.IsSuccessful)
            {
                throw new OtpInvalidatedException("This OTP has been made invalid.");
            }

            if (otpEntity.Tries >= _otpMaxTries)
            {
                throw new OtpExceedsMaxTriesException("You have failed OTP verification too much times.");
            }

            if(_clock.Now > otpEntity.ExpiryTimestampUTC)
            {
                throw new OtpExpiredException("OTP has expired.");
            }


            if (otpEntity.Value != otpToVerify)
            {
                otpEntity.Tries += 1;
                _context.Update(otpEntity);
                await _context.SaveChangesAsync();

                return false;
            }

            //Success
            otpEntity.Tries += 1;
            otpEntity.IsSuccessful = true;
            otpEntity.SuccessTimestampUTC = _clock.Now;
            _context.Update(otpEntity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<OTP> ResendOtpAsync(Guid guid, OtpPurposeEnum purpose)
        {
            var otpEntity = await GetOtpAsync(guid);

            if (otpEntity == null)
            {
                throw new ArgumentException("Invalid GUID", nameof(guid));
            }

            if (otpEntity.OtpPurposeId !=  (int)purpose)
            {
                throw new InvalidOperationException("Resending has faced a mismatch issue in purpose");
            }

            var newOTP = await CreateOtpAsync(otpEntity.Contact, OtpPurposeEnum.Appointment);

            otpEntity.IsInvalidated = true;
            otpEntity.InvalidatedTimestampUTC = _clock.Now;
            _context.Update(otpEntity);
            await _context.SaveChangesAsync();

            return newOTP;
        }

        public int GetOtpMaxTries()
        {
            return _otpMaxTries;
        }

        private async Task SendNotificationForOTPAsync(OTP otp)
        {
            SendSmsDto sendSmsInput = new SendSmsDto
            {
                To = otp.Contact,
                Body = $"OTP: {otp.Prefix}-{otp.Value}"
            };
            await _smsMgr.SendSmsAsync(sendSmsInput);
        }
        
        private string GenerateOtp()
        {
            Random r = new Random();
            var maxNumber = (int)Math.Pow(10, _otpLength);
            var otpValue = r.Next(1, maxNumber).ToString($"D{_otpLength}"); //Padded

            return otpValue;
        }

        private string GeneratePrefix()
        {
            Random r = new Random();
            var maxNumber = (int)Math.Pow(10, _prefixLength);
            var prefixNumber = r.Next(1, maxNumber).ToString($"D{_prefixLength}"); //Padded

            char[] upperAlpha = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToArray();

            var alphaPrefix = upperAlpha[r.Next(0, upperAlpha.Length)];

            var prefix = alphaPrefix + prefixNumber;

            return prefix;
        }
    }
}
