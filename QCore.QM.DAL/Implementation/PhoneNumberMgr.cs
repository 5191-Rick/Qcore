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

namespace QCore.QM.DAL.Implementation
{
    public class PhoneNumberMgr : IPhoneNumberMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<PhoneNumberMgr> _logger;

        public PhoneNumberMgr(QCoreContext context, ILogger<PhoneNumberMgr> logger)
        {
            _context = context;
            _logger = logger;
        }

        public bool IsSingaporeMobileNumber(string mobileNumber)
        {
            return HelperFunctions.IsSingaporeMobileNumber(mobileNumber);
        }

        public bool IsValidSgPhoneNumber(string phoneNumber)
        {
            try
            {
                var pn = PhoneNumberUtil.GetInstance().Parse(phoneNumber, "SG");
                return PhoneNumberUtil.GetInstance().IsValidNumber(pn);
            }
            catch
            {
                return false;
            }
        }

        public string GetE164InternationalPhoneNumberFromSG(string phoneNumber)
        {
            PhoneNumber pn = PhoneNumberUtil.GetInstance().Parse(phoneNumber, "SG");
            string internationalPhoneNumber = PhoneNumberUtil.GetInstance().Format(pn, PhoneNumberFormat.E164);

            return internationalPhoneNumber;
        }
    }
}
