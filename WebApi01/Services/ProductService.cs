using WebApi01.DOTs.ProductsDots;
using WebApi01.Entities;
using WebApi01.Repositories;

namespace WebApi01.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;

        public ProductService(ProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ResponseProduct>> GetAll()
        {
            var products = await _repo.GetAllAsync();

            return products.Select(p => new ResponseProduct
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category.Name
            }).ToList();
        }

        public async Task<ResponseProduct?> GetById(int id)
        {
            var p = await _repo.GetByIdAsync(id);

            if (p == null) return null;

            return new ResponseProduct
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.Category.Name
            };
        }

        public async Task Create(CreateProduct dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };

            await _repo.AddAsync(product);
        }

        public async Task Update(int id, UpdateProduct dto)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) return;

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;

            await _repo.UpdateAsync(product);
        }

        public async Task Delete(int id)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) return;

            await _repo.DeleteAsync(product);
        }
    }
}