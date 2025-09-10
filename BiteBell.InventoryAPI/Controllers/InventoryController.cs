using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text;
using BiteBell.InventoryAPI.DTOs;
using Newtonsoft.Json;

namespace BiteBell.InventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        public InventoryController()
        {
            _httpClient = new HttpClient();
        }



        [HttpGet]
        public async Task<IActionResult> GetInventory()
        {
            //List<InventoryDTO> inventorylist = new List<InventoryDTO>();
            var response = await _httpClient.GetAsync("https://localhost:7212/api/Inventory");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Error fetching inventory from Main API");

            var data = await response.Content.ReadAsStringAsync();
            var inventoryList = JsonConvert.DeserializeObject<List<InventoryDTO>>(data);

            return Ok(inventoryList);
        }

        // GET: api/inventory/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInventoryById(int id)
        {

            var response = await _httpClient.GetAsync($"https://localhost:7212/api/Inventory/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound("Item not found in Main API");

            var data = await response.Content.ReadAsStringAsync();
            var item = JsonConvert.DeserializeObject<InventoryDTO>(data);

            return Ok(item);
        }

        // POST: api/inventory
        [HttpPost]
        public async Task<IActionResult> AddInventory(InventoryCreateDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7212/api/Inventory", content);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Error creating inventory in Main API");

            var data = await response.Content.ReadAsStringAsync();
            var createdInventory = JsonConvert.DeserializeObject<InventoryDTO>(data);

            return Ok(createdInventory);
        }

        // PUT: api/inventory/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInventory(int id, InventoryDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"https://localhost:7212/api/Inventory/{id}", content);

            if (response.IsSuccessStatusCode)
                return Ok("Updated");

            return NotFound("Error updating inventory in Main API");
        }

        // DELETE: api/inventory/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteInventory(int id)
        //{
        //    var response = await _httpClient.DeleteAsync($"https://localhost:7212/api/Inventory/{id}");

        //    if (!response.IsSuccessStatusCode)
        //        return StatusCode((int)response.StatusCode, "Error deleting in Main API");

        //    return Ok("Inventory deleted successfully.");
        //}
    }
}

