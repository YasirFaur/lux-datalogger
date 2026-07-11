using System;
using System.Collections.Generic;
using System.Text;
// System built-in library for cryptographic security
using System.Security.Cryptography;
// System built-in library for string and byte manipulations
using System.Text;
// System built-in library for file and directory paths
using System.IO;

namespace lux_iot
{
    // System built-in library for cryptographic security
    using System.Security.Cryptography;
    // System built-in library for string and byte manipulations
    using System.Text;
    // System built-in library for file and directory paths
    using System.IO;

    public static class SecurityManager
    {
        // Define the path for the settings folder inside the application directory
        private static readonly string SettingsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings");

        // Define the full path for the settings file inside that folder
        public static readonly string SettingsFile = Path.Combine(SettingsFolder, "settings.dat");

        // Function to compute HMAC-SHA256 hash using a password and a salt
        public static string ComputeHMACSHA256(string password, byte[] salt)
        {
            // Initialize the HMACSHA256 algorithm with the secret salt
            using (var hmac = new HMACSHA256(salt))
            {
                // Convert the string password into an array of bytes
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

                // Compute the secure hash bytes from the password bytes
                byte[] hashBytes = hmac.ComputeHash(passwordBytes);

                // Convert the final hash bytes back to a readable Base64 string
                return Convert.ToBase64String(hashBytes);
            }
        }

        // Function to read password from console and mask it with '*' characters
        public static string ReadPassword(string prompt)
        {
            // Display the prompt message to the user
            Console.Write(prompt);

            // Create a StringBuilder object to store the password characters safely
            StringBuilder pass = new StringBuilder();

            // Start an infinite loop to capture keys until Enter is pressed
            while (true)
            {
                // Read a single keypress without showing it on the screen
                var key = Console.ReadKey(true);

                // If the user presses Enter, break the loop
                if (key.Key == ConsoleKey.Enter) break;

                // If the user presses Backspace, handle character deletion
                if (key.Key == ConsoleKey.Backspace)
                {
                    // Check if there is any character to delete in the string
                    if (pass.Length > 0)
                    {
                        // Remove the last character from our password container
                        pass.Remove(pass.Length - 1, 1);
                        // Move cursor back, overwrite with space, and move back again
                        Console.Write("\b \b");
                    }
                }
                // If it is a normal printable character, append it to the password
                else if (key.KeyChar != '\u0000')
                {
                    // Add the character to the password string
                    pass.Append(key.KeyChar);
                    // Print a star character on the screen instead of the actual key
                    Console.Write("*");
                }
            }

            // Print a new line after the user presses Enter
            Console.WriteLine();

            // Convert the collected characters to a normal string and return it
            return pass.ToString();
        }

        // Function to handle the full authentication process (Setup or Login)
        public static bool AuthenticateUser()
        {
            try
            {
                // Check if the settings folder does not exist, then create it
                if (!Directory.Exists(SettingsFolder))
                    Directory.CreateDirectory(SettingsFolder);

                // Scenario 1: First time run - File does not exist, so register a new password
                if (!File.Exists(SettingsFile))
                {
                    Console.WriteLine("=== SECURITY SYSTEM: No registered password found ===");

                    // Read a new password from the user securely
                    string newPassword = ReadPassword("Please set a new password for the application: ");

                    // Generate a unique random key (Salt) to secure the hash
                    byte[] salt = new byte[32];
                    RandomNumberGenerator.Create().GetBytes(salt);

                    // Compute the encrypted hash using the password and the generated salt
                    string hash = ComputeHMACSHA256(newPassword, salt);

                    // Save the Salt and the Hash as two separate lines in the settings file
                    File.WriteAllLines(SettingsFile, new[] { Convert.ToBase64String(salt), hash });
                    Console.WriteLine("Password saved successfully!\n");
                }

                // Scenario 2: File exists - Read saved data to verify identity
                string[] savedData = File.ReadAllLines(SettingsFile);

                // If file content is invalid or incomplete, deny access
                if (savedData.Length < 2) return false;

                // Extract the saved salt and convert it back from Base64 string to bytes
                byte[] savedSalt = Convert.FromBase64String(savedData[0]);
                // Extract the saved encrypted password hash string
                string savedHash = savedData[1];

                // Give the user maximum 3 attempts to log in
                int attempts = 3;
                while (attempts > 0)
                {
                    // Prompt the user for their password
                    string inputPassword = ReadPassword($"Please enter the password (Remaining attempts {attempts}): ");

                    // Hash the user input using the exact same saved salt
                    string inputHash = ComputeHMACSHA256(inputPassword, savedSalt);

                    // Compare the newly calculated hash with the stored hash string
                    if (savedHash.Equals(inputHash))
                    {
                        Console.WriteLine("Verification successful! Launching program...\n");
                        return true;
                    }

                    // If hashes do not match, inform user and decrease attempts count
                    Console.WriteLine("Incorrect password!");
                    attempts--;
                }
            }
            catch (Exception ex)
            {
                // Display error message if any file or security operation fails
                Console.WriteLine($"Security System Error: {ex.Message}");
            }

            // Return false if access is denied or an error occurs
            return false;
        }
    }
}
