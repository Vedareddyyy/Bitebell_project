using System.ComponentModel.DataAnnotations;

namespace BiteBell.API.Models
{
    public class LoginDTO
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

    }
}
