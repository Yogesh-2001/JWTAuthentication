using JWTAuthentication.Interfaces;
using JWTAuthentication.Models.API;
using Microsoft.AspNetCore.Identity;

namespace JWTAuthentication.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<UserAccount> _passwordHasher;
        private readonly UserAccount _user;
        public PasswordService()
        {
            // Use the standard ASP.NET Core PasswordHasher
            _passwordHasher = new PasswordHasher<UserAccount>();
            _user = new UserAccount();
        }
        /// <summary>
        /// Hashes a password using the default Identity hashing algorithm (PBKDF2).
        /// </summary>
        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(_user, password);
        }

        /// <summary>
        /// Verifies an incoming plain-text password against a stored hashed password.
        /// </summary>
        public bool VerifyPassword(string? hashedPassword, string incomingPassword)
        {
            // The VerifyHashedPassword method automatically handles the salting,
            // iteration count, and comparison.
            var result = _passwordHasher.VerifyHashedPassword(
                _user,
                hashedPassword ?? "",
                incomingPassword
            );

            // Returns true if the passwords match, and may suggest a rehash if the algorithm was updated.
            return result == PasswordVerificationResult.Success ||
                   result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
