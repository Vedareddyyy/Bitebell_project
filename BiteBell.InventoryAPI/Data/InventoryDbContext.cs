using BiteBell.InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BiteBell.InventoryAPI.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Inventory> Inventories { get; set; }
    }
}
