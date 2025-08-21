using BiteBell.OrderItemAPI.Data;
using BiteBell.OrderItemAPI.Interfaces;
using BiteBell.OrderItemAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BiteBell.OrderItemAPI.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly OrderItemDbContext _context;

        public OrderItemRepository(OrderItemDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderItem>> GetAllAsync()
        {
            return await _context.OrderItems.ToListAsync();
        }

        public async Task<OrderItem?> GetByIdAsync(int id)
        {
            return await _context.OrderItems.FindAsync(id);
        }

        public async Task<OrderItem> CreateAsync(OrderItem item)
        {
            _context.OrderItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<OrderItem?> UpdateAsync(int id, OrderItem item)
        {
            var existing = await _context.OrderItems.FindAsync(id);
            if (existing == null) return null;

            existing.MenuItemId = item.MenuItemId;
            existing.OrderId = item.OrderId;
            existing.Quantity = item.Quantity;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null) return false;

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
