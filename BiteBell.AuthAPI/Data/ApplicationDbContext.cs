using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BiteBell.AuthAPI.Models;

namespace BiteBell.AuthAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed roles
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "2", Name = "User", NormalizedName = "USER" }
            );

            // Seed an Admin user
            var hasher = new PasswordHasher<ApplicationUser>();
            builder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890", // unique GUID
                    UserName = "admin@bitebell.com",
                    NormalizedUserName = "ADMIN@BITEBELL.COM",
                    Email = "admin@bitebell.com",
                    NormalizedEmail = "ADMIN@BITEBELL.COM",
                    EmailConfirmed = true,
                    Name = "Administrator",  // Added required Name property
                    PhoneNumber = "0000000000", // optional default phone
                    PasswordHash = hasher.HashPassword(null, "Admin@123")
                }
            );
        }
    }
}
