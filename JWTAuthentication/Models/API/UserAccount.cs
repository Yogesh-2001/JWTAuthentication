using System.ComponentModel.DataAnnotations;

namespace JWTAuthentication.Models.API
{
    public class UserAccount
    {
        public int Id { get; set; } 
        public string? UserName { get; set; }
        public string? Password { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public DateTime? CreatedAt { get; set; }

    }
}
