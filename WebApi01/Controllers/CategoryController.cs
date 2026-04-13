using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi01.DOTs.Category;
using WebApi01.Services;

namespace WebApi01.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryService _service;

        public CategoryController(CategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAll());

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategory dto)
        {
            await _service.Create(dto);
            return Ok("Created");
        }
    }
}

