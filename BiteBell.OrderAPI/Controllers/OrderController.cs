using BiteBell.OrderAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace BiteBell.OrderAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        private readonly HttpClient _httpClient;
        //private readonly string _baseUrl = "https://localhost:7212"; // MainAPI base URL

        public OrderController()
        {
            _httpClient = new HttpClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrder()
        {
            List<OrderDTO> Orderlist = new List<OrderDTO>();
            var response = await _httpClient.GetAsync("https://localhost:7212/api/Order");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                Orderlist = JsonConvert.DeserializeObject<List<OrderDTO>>(data);
            }

            return Ok(Orderlist);
        }

        // GET: api/Order/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {

            var response = await _httpClient.GetAsync($"https://localhost:7212/api/Order/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var item = JsonConvert.DeserializeObject<OrderDTO>(data);
                return Ok(item);
            }

            return NotFound("Order not found");
        }

        // POST: api/Order
        [HttpPost]
        public async Task<IActionResult> AddOrder(OrderDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7212/api/Order", content);

            if (response.IsSuccessStatusCode)
                return Ok("Order Placed");

            return NotFound("Error creating item");
        }

        // PUT: api/Order/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, OrderDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"https://localhost:7212/api/Order/{id}", content);

            if (response.IsSuccessStatusCode)
                return Ok("Updated");

            return NotFound("Error creating item");
        }

        //// DELETE: api/Order/{id}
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
