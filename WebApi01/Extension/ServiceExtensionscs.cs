using WebApi01.Repositories;
using WebApi01.Services;

namespace WebApi01.Extension
{
    public static class ServiceExtensionscs
    {
        public static void AddAppServices(this IServiceCollection services)
        {
            services.AddScoped<ProductRepository>();
            services.AddScoped<ProductService>();

            services.AddScoped<CategoryRepository>();
            services.AddScoped<CategoryService>();

            services.AddScoped<CustomerRepository>();
            services.AddScoped<CustomerService>();

            services.AddScoped<OrderService>();
        }
    }
}
