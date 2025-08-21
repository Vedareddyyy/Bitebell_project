using BiteBell.OrderItemAPI.Interfaces;
using BiteBell.OrderItemAPI.Models;

namespace BiteBell.OrderItemAPI.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _repository;

        public OrderItemService(IOrderItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrderItem>> GetAllOrderItemsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<OrderItem?> GetOrderItemByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<OrderItem> CreateOrderItemAsync(OrderItem orderItem)
        {
            return await _repository.CreateAsync(orderItem);
        }

        public async Task<OrderItem?> UpdateOrderItemAsync(int id, OrderItem orderItem)
        {
            return await _repository.UpdateAsync(id, orderItem);
        }

        public async Task<bool> DeleteOrderItemAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
