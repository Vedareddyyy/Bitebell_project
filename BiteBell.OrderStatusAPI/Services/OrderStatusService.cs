using BiteBell.OrderStatusAPI.Services;
using BiteBell.OrderStatusAPI.Models;
using BiteBell.OrderStatusAPI.Repositories;

namespace BiteBell.OrderStatusAPI.Services
{
    public class OrderStatusService : IOrderStatusService
    {
        private readonly IOrderStatusRepository _repository;

        public OrderStatusService(IOrderStatusRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrderStatus>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<OrderStatus?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<OrderStatus> CreateAsync(OrderStatus status)
        {
            return await _repository.CreateAsync(status);
        }

        public async Task<OrderStatus?> UpdateAsync(int id, OrderStatus status)
        {
            return await _repository.UpdateAsync(id, status);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
