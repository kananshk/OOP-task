using System;

namespace ConsoleApp9
{
    // Model
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    // Validation Module
    public static class UserValidator
    {
        public static bool Validate(User user, out string error)
        {
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                error = "Username cannot be empty.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
            {
                error = "Password must be at least 6 characters.";
                return false;
            }
            error = null;
            return true;
        }
    }

    // Service Module
    public class RegistrationService
    {
        public bool Register(User user, out string error)
        {
            if (!UserValidator.Validate(user, out error))
                return false;

            return true;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Registration Demo ===");
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            var user = new User { Username = username, Password = password };
            var service = new RegistrationService();

            if (service.Register(user, out string error))
            {
                Console.WriteLine("Registration successful!");
            }
            else
            {
                Console.WriteLine($"Registration failed: {error}");
            }
        }
    }
}