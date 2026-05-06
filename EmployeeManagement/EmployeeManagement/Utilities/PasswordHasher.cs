using System;

namespace EmployeeManagement.Utilities
{
    /// <summary>
    /// Utility class for generating and verifying password hashes
    /// Use this to create password hashes for testing or initial employee setup
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>
        /// Generates a BCrypt hash for the given password
        /// </summary>
        /// <param name="password">Plain text password</param>
        /// <returns>BCrypt hashed password</returns>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifies if a plain text password matches a hashed password
        /// </summary>
        /// <param name="password">Plain text password</param>
        /// <param name="hashedPassword">BCrypt hashed password</param>
        /// <returns>True if password matches, false otherwise</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        /// <summary>
        /// Example usage - uncomment and run to generate hashes
        /// </summary>
        public static void GenerateTestHashes()
        {
            // Example passwords
            string[] testPasswords = { "Test@123", "Admin@123", "Employee@123" };

            Console.WriteLine("=== Password Hash Generator ===\n");

            foreach (var password in testPasswords)
            {
                string hash = HashPassword(password);
                Console.WriteLine($"Password: {password}");
                Console.WriteLine($"Hash: {hash}");
                Console.WriteLine($"Verification: {VerifyPassword(password, hash)}\n");
            }
        }

        public static bool NeedsRehash(string hashedPassword)
        {
            return BCrypt.Net.BCrypt.PasswordNeedsRehash(hashedPassword, 12);
        }
    }
}
