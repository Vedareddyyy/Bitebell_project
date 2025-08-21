using BiteBell.UserAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BiteBell.UserAPI.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
