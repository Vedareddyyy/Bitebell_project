using Microsoft.AspNetCore.Mvc;
using BiteBell.Models;
using BiteBell.Repositories;

namespace BiteBell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderStatusController : ControllerBase
    {
        private readonly IOrderStatusRepository _repository;

        public OrderStatusController(IOrderStatusRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var statuses = await _repository.GetAll();
            return Ok(statuses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var status = await _repository.GetById(id);
            if (status == null) return NotFound();
            return Ok(status);
        }

        [HttpPost]
        public async Task<IActionResult> Add(OrderStatus status)
        {
            await _repository.Add(status);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(OrderStatus status)
        {
            await _repository.Update(status);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.Delete(id);
            return Ok();
        }
    }
}
