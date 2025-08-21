using BiteBell.OrderItemAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BiteBell.OrderItemAPI.Data
{
    public class OrderItemDbContext : DbContext
    {
        public OrderItemDbContext(DbContextOptions<OrderItemDbContext> options) : base(options) { }

        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
