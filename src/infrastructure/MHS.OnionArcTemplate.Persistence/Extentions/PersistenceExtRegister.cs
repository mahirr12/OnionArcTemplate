using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Persistence.Data;
using MHS.OnionArcTemplate.Persistence.Repository;
using MHS.OnionArcTemplate.Persistence.Repository.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MHS.OnionArcTemplate.Persistence.Extentions
{
    public static class PersistenceExtRegister
    {
        public static IServiceCollection AddDbRegister(this IServiceCollection services, IConfiguration configuration )
        {
            services.AddDbContext<AppDbContext>(options =>
            {
               // options.UseInMemoryDatabase(configuration.GetConnectionString("InMemoryConnection")); // Replace with your actual connection string
               options.UseSqlServer(configuration.GetConnectionString("DefaultMSSQLConnection"), sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly("MHS.OnionArcTemplate.Persistence");
                });
            });


            services.AddIdentity<AppUser, AppRole>()
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

          
            return services;
        }
        public static IServiceCollection AddRepositoryRegister(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
