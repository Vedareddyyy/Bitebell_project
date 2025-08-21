using BiteBell.PaymentAPI.Models;
using BiteBell.PaymentAPI.Repositories;

namespace BiteBell.PaymentAPI.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;

        public PaymentService(IPaymentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            return await _repository.CreateAsync(payment);
        }

        public async Task<Payment?> UpdateAsync(int id, Payment payment)
        {
            return await _repository.UpdateAsync(id, payment);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
