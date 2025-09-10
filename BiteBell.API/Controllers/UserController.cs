using Microsoft.AspNetCore.Mvc;
using BiteBell.Models;
using BiteBell.Repositories;
using BiteBell.API.Models;

namespace BiteBell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public UserController(IUserRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            var users = await _repository.GetAll();
            return Ok(users);
        }

        [HttpPost("login")]
        public async Task<IActionResult> login(LoginDTO loginDTO)
        {
            var user = await _repository.Login(loginDTO);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(Guid id)
        {
            var user = await _repository.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult> Create(User user)
        {
            try
            {

                await _repository.Add(user);
                return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, User user)
        {
            
            if (id != user.UserId.ToString()) 
                return BadRequest();

            await _repository.Update(user);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _repository.Delete(id);
            return NoContent();
        }
    }
}
