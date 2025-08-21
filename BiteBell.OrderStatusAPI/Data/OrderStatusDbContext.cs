using BiteBell.OrderStatusAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BiteBell.OrderStatusAPI.Data
{
    public class OrderStatusDbContext : DbContext
    {
        public OrderStatusDbContext(DbContextOptions<OrderStatusDbContext> options) : base(options) { }

        public DbSet<OrderStatus> OrderStatuses { get; set; }
    }
}
