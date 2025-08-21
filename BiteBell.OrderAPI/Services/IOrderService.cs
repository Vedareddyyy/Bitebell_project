using BiteBell.OrderAPI.Models;

namespace BiteBell.OrderAPI.Services
{
    public interface IOrderService
    {
        IEnumerable<Order> GetAllOrders();
    }
}
