using System.Text.RegularExpressions;

namespace AutoCare.Helpers
{
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return text == null || text.Trim().Length == 0;
        }

        public static bool IsValidName(string text)
        {
            if (IsEmpty(text))
            {
                return false;
            }

            int letters = 0;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    letters++;
                }

                if (char.IsDigit(c) || char.IsSymbol(c))
                {
                    return false;
                }

                if (char.IsPunctuation(c) && c != '.' && c != '-' && c != '\'')
                {
                    return false;
                }
            }

            return letters >= 3;
        }

        public static bool IsValidEmail(string text)
        {
            if (IsEmpty(text))
            {
                return false;
            }

            return Regex.IsMatch(text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string text)
        {
            if (IsEmpty(text))
            {
                return false;
            }

            return Regex.IsMatch(text.Trim(), @"^01[0-9]{9}$");
        }

        public static bool IsStrongPassword(string text)
        {
            if (text == null || text.Length < 8)
            {
                return false;
            }

            bool hasLetter = false;
            bool hasDigit = false;

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    hasLetter = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
            }

            return hasLetter && hasDigit;
        }

        public static bool IsValidRegistration(string text)
        {
            if (IsEmpty(text))
            {
                return false;
            }

            return Regex.IsMatch(text.Trim(), @"^[A-Za-z0-9][A-Za-z0-9 \-]{3,19}$");
        }

        public static bool IsValidBrandOrModel(string text)
        {
            if (IsEmpty(text))
            {
                return false;
            }

            return Regex.IsMatch(text.Trim(), @"^[A-Za-z0-9][A-Za-z0-9 .\-]{1,49}$");
        }
    }
}