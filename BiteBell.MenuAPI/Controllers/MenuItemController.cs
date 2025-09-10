using BiteBell.MenuAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace BiteBell.MenuAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {

        private readonly HttpClient _httpClient;
        //private readonly string _baseUrl = "https://localhost:7212"; // MainAPI base URL

        public MenuItemController()
        {
            _httpClient = new HttpClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetMenuItems()
        {
            List<MenuItemDTO> MenuItemlist = new List<MenuItemDTO>();
            var response = await _httpClient.GetAsync("https://localhost:7212/api/MenuItem");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                MenuItemlist = JsonConvert.DeserializeObject<List<MenuItemDTO>>(data);
            }

            return Ok(MenuItemlist);
        }

        // GET: api/MenuItem/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMenuItemById(int id)
        {

            var response = await _httpClient.GetAsync($"https://localhost:7212/api/MenuItem/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var item = JsonConvert.DeserializeObject<MenuItemDTO>(data);
                return Ok(item);
            }

            return NotFound("Items not found");
        }

        // POST: api/MenuItem
        [HttpPost]
        public async Task<IActionResult> AddMenuItem(MenuItemDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7212/api/MenuItem", content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                int itemId = int.Parse(result);
                return Ok(itemId);
            }
            return BadRequest("Error creating item");
        }

        // PUT: api/MenuItem/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(int id, MenuItemDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"https://localhost:7212/api/MenuItem/{id}", content);

            if (response.IsSuccessStatusCode)
                return Ok("Updated");

            return NotFound("Error creating item");
        }

        // DELETE: api/inventory/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteMenuItem(int id)
        //{
        //    var response = await _httpClient.DeleteAsync($"https://localhost:7212/api/MenuItem/{id}");

        //    if (!response.IsSuccessStatusCode)
        //        return StatusCode((int)response.StatusCode, "Error deleting in Main API");

        //    return Ok("Inventory deleted successfully.");
        //}
    }
}
