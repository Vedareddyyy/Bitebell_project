using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class RegisterModel
    {
        [Required]
        public required string FullName { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")] // Match password
        public required string ConfirmPassword { get; set; }

        [Required]
        [Phone]
        public required string PhoneNumber { get; set; }

    }
}
