using WebApi01.DOTs.Category;
using WebApi01.Entities;
using WebApi01.Repositories;

namespace WebApi01.Services
{
    public class CategoryService
    {
        private readonly CategoryRepository _repo;

        public CategoryService(CategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CategoryDTO>> GetAll()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
        }

        public async Task Create(CreateCategory dto)
        {
            await _repo.AddAsync(new Category { Name = dto.Name });
        }
    }
}
