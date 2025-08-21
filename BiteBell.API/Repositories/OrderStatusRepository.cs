using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BiteBell.Models;
using BiteBell.Data;

namespace BiteBell.Repositories
{
    public class OrderStatusRepository : IOrderStatusRepository
    {
        private readonly AppDbContext _context;

        public OrderStatusRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderStatus>> GetAll()
        {
            return await _context.OrderStatuses.ToListAsync();
        }

        public async Task<OrderStatus> GetById(int id)
        {
            return await _context.OrderStatuses.FindAsync(id);
        }

        public async Task Add(OrderStatus status)
        {
            await _context.OrderStatuses.AddAsync(status);
            await _context.SaveChangesAsync();
        }

        public async Task Update(OrderStatus status)
        {
            _context.OrderStatuses.Update(status);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var status = await _context.OrderStatuses.FindAsync(id);
            if (status != null)
            {
                _context.OrderStatuses.Remove(status);
                await _context.SaveChangesAsync();
            }
        }
    }
}
