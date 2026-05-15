using Ecomerce.core.Interfaces;
using Ecomerce.Infrastructure.Data;
using Ecomerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecomerce.Infrastructure
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection infrastructerConfiguration(this IServiceCollection services ,IConfiguration cofig)
        {

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepositry<>));
      
            services.AddScoped<IUnitOfWork, UnitOFWork>();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer( cofig.GetConnectionString("EcomerceDb"));
            });

            return services;
        }
    }
}
