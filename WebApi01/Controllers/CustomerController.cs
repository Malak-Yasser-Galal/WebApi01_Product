using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi01.DOTs.Customer;
using WebApi01.Services;

namespace WebApi01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _service;

        public CustomerController(CustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAll());

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomer dto)
        {
            await _service.Create(dto);
            return Ok("Created");
        }
    }
}
