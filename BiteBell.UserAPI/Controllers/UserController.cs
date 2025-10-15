  using BiteBell.UserAPI.DTOs;
using BiteBell.UserAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;

namespace BiteBell.UserAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly HttpClient _httpClient;
        //private readonly string _baseUrl = "https://localhost:7212"; // MainAPI base URL
        private readonly IConfiguration _config;
        public UserController(IConfiguration config)
        {
            _httpClient = new HttpClient();
            _config = config;
        }

        string GenerateJwtToken()
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var expiry = Convert.ToInt32(_config["Jwt:ExpiresInMinutes"]);
            var Sectoken = new JwtSecurityToken(_config["Jwt:Issuer"],
              _config["Jwt:Audience"],
              null,
              expires: DateTime.Now.AddMinutes(expiry),
              signingCredentials: credentials);

            var token = new JwtSecurityTokenHandler().WriteToken(Sectoken);
            return token;
        }

       
        [HttpGet]
        public IActionResult Register()
        {
            return new ViewResult { ViewName = "Account.Register" };
        }


        [HttpGet]
        public IActionResult Login()
        {
            return new ViewResult { ViewName = "Account.Login" };
        }





        [HttpPost("login")]
        public async Task<IActionResult> login(LoginDTO loginDTO)
        {
            try
            {
               
                var json = JsonConvert.SerializeObject(loginDTO);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                UserDTO user = null;
                var response = await _httpClient.PostAsync("https://localhost:7212/api/User/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var data =await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    user = System.Text.Json.JsonSerializer.Deserialize<UserDTO>(data, options);
                }
                var token = GenerateJwtToken();
                var authresponse = new AuthResponse { Token = token, UserId = user.UserId, UserName=user.FullName, UserRole=user.UserRole};
                return Ok(authresponse);
            }
            catch (Exception ex)
            {

                return BadRequest($"Error - {ex.Message}");
            }

            return NotFound("Invalid Credentials");

        }

       
        [HttpGet]
        public async Task<IActionResult> GetUser()
        {
            List<UserDTO> Userlist = new List<UserDTO>();
            var response = await _httpClient.GetAsync("https://localhost:7212/api/User");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                Userlist = JsonConvert.DeserializeObject<List<UserDTO>>(data);
            }

            return Ok(Userlist);
        }

        // GET: api/User/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> UserById(string id)
        {

            var response = await _httpClient.GetAsync($"https://localhost:7212/api/User/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var item = JsonConvert.DeserializeObject<UserDTO>(data);
                return Ok(item);
            }

            return NotFound("Not found");
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> AddUser(UserCreateDTO dto)
        {
            try
            {
                dto.UserRole = "User";
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://localhost:7212/api/User", content);

                if (response.IsSuccessStatusCode)
                    return Ok("User Created");
            }
            catch (Exception ex)
            {

                return BadRequest($"Error - {ex.Message}");
            }

            return BadRequest("Failed to create user");
        }

        // PUT: api/User/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, UserDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"https://localhost:7212/api/User/{id}", content);

            if (response.IsSuccessStatusCode)
                return Ok("User Updated");

            return BadRequest("Error in updating User");
        }

        //// DELETE: api/iUser/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteInventory(int id)
        //{
        //    var response = await _httpClient.DeleteAsync($"https://localhost:7212/api/User/{id}");

        //    if (!response.IsSuccessStatusCode)
        //        return StatusCode((int)response.StatusCode, "Error deleting in Main API");

        //    return Ok("Inventory deleted successfully.");
        //}
    }
}
