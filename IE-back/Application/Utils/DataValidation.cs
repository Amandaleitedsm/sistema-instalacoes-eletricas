using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Utils
{
    public static class DataValidation
    {
        public static bool IsValidEmailRegex(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
        }

        public static bool SenhaValida(string senha)
        {
            return senha.Length >= 6 &&
                   senha.All(char.IsLetterOrDigit) &&
                   senha.Any(char.IsLetter) &&
                   senha.Any(char.IsUpper) &&
                   senha.Any(char.IsDigit);
        }
    }
}
