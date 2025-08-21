using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class UserRole
    {
        [Required]
        public Guid UserId { get; set; }     // FK → User

        [Required]
        public int RoleId { get; set; }      // FK → Role
    }
}
