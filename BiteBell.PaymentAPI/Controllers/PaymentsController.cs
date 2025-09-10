using BiteBell.PaymentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
namespace BiteBell.PaymentAPI.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {

        private readonly HttpClient _httpClient;
        //private readonly string _baseUrl = "https://localhost:7212"; // MainAPI base URL

        public PaymentController()
        {
            _httpClient = new HttpClient();
        }



        [HttpGet]
        public async Task<IActionResult> GetPayment()
        {
            List<PaymentDTO> Paymentlist = new List<PaymentDTO>();
            var response = await _httpClient.GetAsync("https://localhost:7212/api/Payment");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                Paymentlist = JsonConvert.DeserializeObject<List<PaymentDTO>>(data);
            }

            return Ok(Paymentlist);
        }

        // GET: api/OrderStatus/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPaymentById(int id)
        {

            var response = await _httpClient.GetAsync($"https://localhost:7212/api/Payment/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                var item = JsonConvert.DeserializeObject<PaymentDTO>(data);
                return Ok(item);
            }

            return NotFound("Not found");
        }

        // POST: api/OrderStatus
        [HttpPost]
        public async Task<IActionResult> AddPayment(PaymentDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7212/api/Payment", content);

            if (response.IsSuccessStatusCode)
                return Ok("Created");

            return NotFound("Error creating item");
        }

        // PUT: api/OrderStatus/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(int id, PaymentDTO dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"https://localhost:7212/api/Payment/{id}", content);

            if (response.IsSuccessStatusCode)
                return Ok("Updated");

            return NotFound("Error creating item");
        }

        //// DELETE: api/inventory/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteInventory(int id)
        //{
        //    var response = await _httpClient.DeleteAsync($"https://localhost:7212/api/OrderStatus/{id}");

        //    if (!response.IsSuccessStatusCode)
        //        return StatusCode((int)response.StatusCode, "Error deleting in Main API");

        //    return Ok("Inventory deleted successfully.");
        //}
    }
}
