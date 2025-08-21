using Microsoft.AspNetCore.Identity;

namespace BiteBell.AuthAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }
}
