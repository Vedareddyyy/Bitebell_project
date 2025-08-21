using BiteBell.OrderAPI.Models;
using BiteBell.OrderAPI.Data;

namespace BiteBell.OrderAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly OrderDbContext _context;

        public OrderService(OrderDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return _context.Orders.ToList();
        }
    }
}
