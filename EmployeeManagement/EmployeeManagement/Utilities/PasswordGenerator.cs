using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagement.Utilities
{
    /// <summary>
    /// Utility class for generating secure random passwords
    /// </summary>
    public static class PasswordGenerator
    {
        private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string DigitChars = "0123456789";
        private const string SpecialChars = "!@#$%^&*";

        /// <summary>
        /// Generates a secure random password
        /// </summary>
        /// <param name="length">Length of the password (default: 12)</param>
        /// <param name="includeUppercase">Include uppercase letters (default: true)</param>
        /// <param name="includeLowercase">Include lowercase letters (default: true)</param>
        /// <param name="includeDigits">Include digits (default: true)</param>
        /// <param name="includeSpecialChars">Include special characters (default: true)</param>
        /// <returns>Generated password</returns>
        public static string GeneratePassword(
            int length = 12,
            bool includeUppercase = true,
            bool includeLowercase = true,
            bool includeDigits = true,
            bool includeSpecialChars = true)
        {
            if (length < 8)
                throw new ArgumentException("Password length must be at least 8 characters", nameof(length));

            var charSet = new StringBuilder();
            var password = new StringBuilder();

            // Build character set
            if (includeUppercase) charSet.Append(UppercaseChars);
            if (includeLowercase) charSet.Append(LowercaseChars);
            if (includeDigits) charSet.Append(DigitChars);
            if (includeSpecialChars) charSet.Append(SpecialChars);

            if (charSet.Length == 0)
                throw new ArgumentException("At least one character type must be included");

            // Ensure at least one character from each selected type
            if (includeUppercase)
                password.Append(UppercaseChars[RandomNumberGenerator.GetInt32(UppercaseChars.Length)]);
            if (includeLowercase)
                password.Append(LowercaseChars[RandomNumberGenerator.GetInt32(LowercaseChars.Length)]);
            if (includeDigits)
                password.Append(DigitChars[RandomNumberGenerator.GetInt32(DigitChars.Length)]);
            if (includeSpecialChars)
                password.Append(SpecialChars[RandomNumberGenerator.GetInt32(SpecialChars.Length)]);

            // Fill remaining length with random characters from the full set
            var allChars = charSet.ToString();
            for (int i = password.Length; i < length; i++)
            {
                password.Append(allChars[RandomNumberGenerator.GetInt32(allChars.Length)]);
            }

            // Shuffle the password to avoid predictable patterns
            return Shuffle(password.ToString());
        }

        /// <summary>
        /// Generates a simple memorable password (e.g., Word1234!)
        /// </summary>
        /// <returns>Generated memorable password</returns>
        public static string GenerateMemorablePassword()
        {
            var words = new[] { "Welcome", "Hello", "Start", "Begin", "Access", "Login", "Portal", "System" };
            var word = words[RandomNumberGenerator.GetInt32(words.Length)];
            var number = RandomNumberGenerator.GetInt32(1000, 9999);
            var special = SpecialChars[RandomNumberGenerator.GetInt32(SpecialChars.Length)];

            return $"{word}{number}{special}";
        }

        /// <summary>
        /// Shuffles a string randomly
        /// </summary>
        private static string Shuffle(string input)
        {
            var array = input.ToCharArray();
            int n = array.Length;

            for (int i = n - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                var temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }

            return new string(array);
        }
    }
}
