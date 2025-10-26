namespace JWTAuthentication.Interfaces
{
    public interface IPasswordService
    {
        // Hash the password for storage
        string HashPassword(string password);

        // Verify the incoming password against the stored hash
        bool VerifyPassword(string ? hashedPassword, string incomingPassword);
    }
}
