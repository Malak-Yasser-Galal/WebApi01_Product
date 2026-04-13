using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi01.DOTs.Order;
using WebApi01.Services;

namespace WebApi01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _service;

        public OrderController(OrderService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrder dto)
        {
            await _service.CreateOrder(dto);
            return Ok("Order created");
        }
    }
}
