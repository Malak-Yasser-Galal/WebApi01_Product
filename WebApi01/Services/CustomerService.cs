using WebApi01.DOTs.Customer;
using WebApi01.Entities;
using WebApi01.Repositories;

namespace WebApi01.Services
{
    public class CustomerService
    {
        private readonly CustomerRepository _repo;

        public CustomerService(CustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CustomerDTO>> GetAll()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(c => new CustomerDTO
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email
            }).ToList();
        }

        public async Task Create(CreateCustomer dto)
        {
            await _repo.AddAsync(new Customer
            {
                Name = dto.Name,
                Email = dto.Email
            });
        }
    }
}
