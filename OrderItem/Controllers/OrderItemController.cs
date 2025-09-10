using BiteBell.OrderItemAPI.Models;

using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace BiteBell.OrderItemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemController : ControllerBase
    {
   
            private readonly HttpClient _httpClient;
            //private readonly string _baseUrl = "https://localhost:7212"; // MainAPI base URL

            public OrderItemController()
            {
                _httpClient = new HttpClient();
            }



            [HttpGet]
            public async Task<IActionResult> GetOrderItem()
            {
                List<OrderItemDTO> orderitemlist = new List<OrderItemDTO>();
                var response = await _httpClient.GetAsync("https://localhost:7212/api/OrderItem");

                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    orderitemlist = JsonConvert.DeserializeObject<List<OrderItemDTO>>(data);
                }

                return Ok(orderitemlist);
            }

            // GET: api/inventory/{id}
            [HttpGet("{id}")]
            public async Task<IActionResult> GetOrderItemById(int id)
            {

                var response = await _httpClient.GetAsync($"https://localhost:7212/api/OrderItem/{id}");

                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    var item = JsonConvert.DeserializeObject<OrderItemDTO>(data);
                    return Ok(item);
                }

                return NotFound("Items not found");
            }

            // POST: api/inventory
            [HttpPost]
            public async Task<IActionResult> AddOrderItem(OrderItemDTO dto)
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://localhost:7212/api/OrderItem", content);

                if (response.IsSuccessStatusCode)
                    return Ok("Created");

                return NotFound("Error creating item");
            }

            // PUT: api/inventory/{id}
            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateOrderItem(int id, OrderItemDTO dto)
            {
                var json = JsonConvert.SerializeObject(dto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"https://localhost:7212/api/OrderItem/{id}", content);

                if (response.IsSuccessStatusCode)
                    return Ok("Updated");

                return NotFound("Error creating item");
            }

            //// DELETE: api/inventory/{id}
            //[HttpDelete("{id}")]
            //public async Task<IActionResult> DeleteInventory(int id)
            //{
            //    var response = await _httpClient.DeleteAsync($"https://localhost:7212/api/OrderItem/{id}");

            //    if (!response.IsSuccessStatusCode)
            //        return StatusCode((int)response.StatusCode, "Error deleting in Main API");

            //    return Ok("Inventory deleted successfully.");
            //}
        }
    }

