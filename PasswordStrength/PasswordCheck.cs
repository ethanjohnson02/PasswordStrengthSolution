using System;
using System.Linq;

namespace PasswordStrength
{
    public static class PasswordCheck
    {
        public static string CheckStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return "INELIGABLE";

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            var hasSymbol = password.Any(ch => !char.IsLetterOrDigit(ch));


            return (Convert.ToInt32(hasUpper) +
                              Convert.ToInt32(hasLower) +
                              Convert.ToInt32(hasDigit) +
                              Convert.ToInt32(hasSymbol)) switch
            {
                0 => "INELIGABLE",
                1 => "WEAK",
                2 or 3 => "MEDIUM",
                4 => "STRONG",
                _ => "INELIGABLE"
            };
        }
    }
}
