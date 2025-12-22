using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;

namespace QCore.QM.Helpers
{
    public class TOTPHelper
    {
        //private readonly INodaClock _clock;
    
        private const int StepSeconds =60;
        private const int TotpLength =9;
        private const long HardCodedTime = 160000;

        //public TOTPHelper(INodaClock clock)
        //{
        //    _clock = clock;
        //}

        public string GenerateTOTP(string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);

           
            long timeStep = GetCurrentTimeStepNumber();

           
            var timeBytes = BitConverter.GetBytes(timeStep);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(timeBytes);

            
            using var hmac = new HMACSHA1(keyBytes);
            var hash = hmac.ComputeHash(timeBytes);

       
            int offset = hash[^1] & 0x0F;
            int binary =
                ((hash[offset] & 0x7f) << 24) |
                ((hash[offset + 1] & 0xff) << 16) |
                ((hash[offset + 2] & 0xff) << 8) |
                (hash[offset + 3] & 0xff);

            int otp = binary % (int)Math.Pow(10, TotpLength);

            // Return zero-padded TOTP (e.g., "034981")
            return otp.ToString(new string('0', TotpLength));
        }

       
        public bool ValidateTOTP(string secretKey, string userInput, int allowedDrift = 3)
        {
            long currentStep = GetCurrentTimeStepNumber();

      
            for (int i = -allowedDrift; i <= allowedDrift; i++)
            {
                long step = currentStep + i;
                string expected = GenerateTOTPForStep(secretKey, step);
                if (expected == userInput)
                    return true;
            }

            return false;
        }

        private string GenerateTOTPForStep(string secretKey, long timeStep)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var timeBytes = BitConverter.GetBytes(timeStep);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(timeBytes);

            using var hmac = new HMACSHA1(keyBytes);
            var hash = hmac.ComputeHash(timeBytes);

            int offset = hash[^1] & 0x0F;
            int binary =
                ((hash[offset] & 0x7f) << 24) |
                ((hash[offset + 1] & 0xff) << 16) |
                ((hash[offset + 2] & 0xff) << 8) |
                (hash[offset + 3] & 0xff);

            int otp = binary % (int)Math.Pow(10, TotpLength);
            return otp.ToString(new string('0', TotpLength));
        }

        
        private long GetCurrentTimeStepNumber()
        {

            //var instant = _clock.Now;
            //var unixTime = instant.ToUnixTimeSeconds();
            //return unixTime / StepSeconds;
            return HardCodedTime / StepSeconds;
        }
    }
}