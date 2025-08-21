using Microsoft.AspNetCore.Mvc;
using BiteBell.Models;
using BiteBell.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BiteBell.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;

        public OrderController(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetAll()
        {
            var orders = await _orderRepo.GetAll();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetById(int id)
        {
            var order = await _orderRepo.GetById(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Order order)
        {
            await _orderRepo.Add(order);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Order updatedOrder)
        {
            if (id != updatedOrder.OrderId) return BadRequest();
            await _orderRepo.Update(updatedOrder);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _orderRepo.Delete(id);
            return NoContent();
        }
    }
}
