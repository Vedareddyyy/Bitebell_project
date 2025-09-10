using Microsoft.AspNetCore.Mvc;
using BiteBell.Models;
using BiteBell.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace BiteBell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemController : ControllerBase
    {
        private readonly IMenuItemRepository _menuItemRepo;

        public MenuItemController(IMenuItemRepository menuItemRepo)
        {
            _menuItemRepo = menuItemRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuItem>>> GetAll()
        {
            var items = await _menuItemRepo.GetAll();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MenuItem>> GetById(int id)
        {
            var item = await _menuItemRepo.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult> Add(MenuItem item)
        {
            await _menuItemRepo.Add(item);
            return Ok(item.ItemId);
             
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, MenuItem item)
        {
            if (id != item.ItemId) return BadRequest();
            await _menuItemRepo.Update(item);
            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    await _menuItemRepo.Delete(id);
        //    return NoContent();
        //}
    }
}
