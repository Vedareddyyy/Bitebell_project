using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class Role
    {
        public int RoleId { get; set; }

        [Required]
        public required string RoleName { get; set; }

    }

}
