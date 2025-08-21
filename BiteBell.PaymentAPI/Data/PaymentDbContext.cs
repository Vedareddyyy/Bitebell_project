using Microsoft.EntityFrameworkCore;
using BiteBell.PaymentAPI.Models;

namespace BiteBell.PaymentAPI.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

        public DbSet<Payment> Payments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=BiteBellPaymentDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
