using Microsoft.AspNetCore.Mvc;
using BiteBell.Models;
using BiteBell.Repositories;

namespace BiteBell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemRepository _repository;

        public OrderItemController(IOrderItemRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _repository.GetAll();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _repository.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Add(OrderItem item)
        {
            await _repository.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = item.OrderItemId }, item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OrderItem item)
        {
            if (id != item.OrderItemId) return BadRequest();
            await _repository.Update(item);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.Delete(id);
            return NoContent();
        }
    }
}
