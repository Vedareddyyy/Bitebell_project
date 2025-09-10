using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; } = new Guid();

        [Required]
        public required string FullName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        public string? PhoneNumber { get; set; }  // Optional, so make it nullable

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //userrole str
        public string UserRole { get; set; }
    }
}
