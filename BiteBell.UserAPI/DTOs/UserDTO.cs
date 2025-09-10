using System.ComponentModel.DataAnnotations;

namespace BiteBell.UserAPI.Models
{
    public class UserDTO
    {
       
        public string? UserId { get; set; }

        [Required]
        public required string FullName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        public string? PhoneNumber { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string UserRole { get; set; }
    }

    public class UserCreateDTO
    {
    

        [Required]
        public required string FullName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        public string? PhoneNumber { get; set; }  // Optional, so make it nullable

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? UserRole { get; set; }
    }
}
