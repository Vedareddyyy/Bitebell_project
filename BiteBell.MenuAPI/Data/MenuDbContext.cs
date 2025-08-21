using BiteBell.MenuAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BiteBell.MenuAPI.Data
{
    public class MenuDbContext : DbContext
    {
        public MenuDbContext(DbContextOptions<MenuDbContext> options) : base(options) { }

        public DbSet<MenuItem> MenuItems { get; set; }
    }
}
