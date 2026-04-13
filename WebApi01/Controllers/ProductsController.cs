using Microsoft.AspNetCore.Mvc;
using WebApi01.Services;
using WebApi01.DOTs.ProductsDots;
using WebApi01.Result;

namespace WebApi01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }

        // ✅ Get All
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAll();

            return Ok(new Result<List<ResponseProduct>>
            {
                Success = true,
                Message = "Products retrieved successfully",
                Data = products
            });
        }

        // ✅ Get By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetById(id);

            if (result == null)
                return NotFound(value: new Result<string>
                {
                    Success = false,
                    Message = "Product not found"
                });

            return Ok(new Result<ResponseProduct>
            {
                Success = true,
                Message = "Product retrieved successfully",
                Data = result
            });
        }

        // ✅ Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateProduct dto)
        {
            await _service.Create(dto);

            return Ok(new Result<string>
            {
                Success = true,
                Message = "Product created"
            });
        }

        // ✅ Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProduct dto)
        {
            await _service.Update(id, dto);

            return Ok(new Result<string>
            {
                Success = true,
                Message = "Product updated"
            });
        }

        // ✅ Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);

            return Ok(new Result<string>
            {
                Success = true,
                Message = "Product deleted"
            });
        }
    }
}