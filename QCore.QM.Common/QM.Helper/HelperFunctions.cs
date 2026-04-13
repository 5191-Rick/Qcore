using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace QCore.QM.Common.Helper
{
    public class HelperFunctions
    {
        /*
        public static String SHA256_Hash(string value)
        {
            StringBuilder Sb = new StringBuilder();

            using (var hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }
        */
        public static bool IsValidEmail(string emailString)
        {
            bool isEmail = Regex.IsMatch(emailString, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);

            return isEmail;
        }

        public static bool IsValidEmailList(string emailListString)
        {
            bool isEmailList = Regex.IsMatch(emailListString, @"^[\W]*([\w+\-.%]+@[\w\-.]+\.[A-Za-z]{2,4}[\W]*,{1}[\W]*)*([\w+\-.%]+@[\w\-.]+\.[A-Za-z]{2,4})[\W]*$", RegexOptions.IgnoreCase);

            return isEmailList;
        }

        public static bool IsSingaporeMobileNumber(string handphoneString)
        {
            bool isMobileNumber = Regex.IsMatch(handphoneString.Trim(), @"^(\+65)?(8|9)\d{7}$", RegexOptions.IgnoreCase);

            return isMobileNumber;
        }


    }
}