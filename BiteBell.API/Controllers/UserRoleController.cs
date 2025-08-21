using Microsoft.AspNetCore.Mvc;
using BiteBell.Models;
using BiteBell.Repositories;

namespace BiteBell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleRepository _repository;

        public UserRoleController(IUserRoleRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _repository.GetAll();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var role = await _repository.GetById(id);
            if (role == null) return NotFound();
            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserRole userRole)
        {
            await _repository.Add(userRole);
            return Ok(userRole);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserRole updated)
        {
            var existing = await _repository.GetById(id);
            if (existing == null) return NotFound();

            existing.UserId = updated.UserId;
            existing.RoleId = updated.RoleId;

            await _repository.Update(existing);
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _repository.GetById(id);
            if (role == null) return NotFound();

            await _repository.Delete(id);
            return NoContent();
        }
    }
}
