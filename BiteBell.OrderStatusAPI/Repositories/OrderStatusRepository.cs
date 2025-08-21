using BiteBell.OrderStatusAPI.Data;
using BiteBell.OrderStatusAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BiteBell.OrderStatusAPI.Repositories
{
    public class OrderStatusRepository : IOrderStatusRepository
    {
        private readonly OrderStatusDbContext _context;

        public OrderStatusRepository(OrderStatusDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderStatus>> GetAllAsync() => await _context.OrderStatuses.ToListAsync();

        public async Task<OrderStatus?> GetByIdAsync(int id) => await _context.OrderStatuses.FindAsync(id);

        public async Task<OrderStatus> CreateAsync(OrderStatus status)
        {
            _context.OrderStatuses.Add(status);
            await _context.SaveChangesAsync();
            return status;
        }

        public async Task<OrderStatus?> UpdateAsync(int id, OrderStatus status)
        {
            var existing = await _context.OrderStatuses.FindAsync(id);
            if (existing == null) return null;

            existing.Status = status.Status;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var status = await _context.OrderStatuses.FindAsync(id);
            if (status == null) return false;

            _context.OrderStatuses.Remove(status);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
