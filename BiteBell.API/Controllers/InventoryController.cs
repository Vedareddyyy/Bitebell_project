using Microsoft.AspNetCore.Mvc;
using BiteBell.Repositories;
using BiteBell.Models;
using BiteBell.API.Models;

namespace BiteBell.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryRepository _repository;

        public InventoryController(IInventoryRepository repository)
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
        public async Task<IActionResult> Create(Inventory inventory)
        {
            await _repository.Add(inventory);
            return CreatedAtAction(nameof(GetById), new { id = inventory.InventoryId }, inventory);

        }



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Inventory inventory)
        {
            if (id != inventory.InventoryId) return BadRequest();
            await _repository.Update(inventory);
            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> ByItemId(int id)
        //{
            
        //    await _repository.Delete(id);
        //    return NoContent();
        //}
    }
}
