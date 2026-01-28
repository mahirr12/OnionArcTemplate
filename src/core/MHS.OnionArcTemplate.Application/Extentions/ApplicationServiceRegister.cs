using MHS.OnionArcTemplate.Application.Mapper;
using MHS.OnionArcTemplate.Application.Mapper.Employees;
using MHS.OnionArcTemplate.Application.Services;
using MHS.OnionArcTemplate.Application.Services.Common;
using MHS.OnionArcTemplate.Application.Services.Enum;
using MHS.OnionArcTemplate.Application.Services.JWT;
using MHS.OnionArcTemplate.Contracts.Abstraction.Common;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services.Enum;
using MHS.OnionArcTemplate.Contracts.DTOs.Employee;
using MHS.OnionArcTemplate.Contracts.Mapper;
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace MHS.OnionArcTemplate.Application.Extentions
{
    public static class ApplicationServiceRegister
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericService<,>), typeof(GenericService<,>));


            services.AddScoped<ITokenHandler, TokenHandler>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IEnumCategoryService, EnumCategoryService>();
            services.AddScoped<IEnumValueService, EnumValueService>();

            services.AddAutoMapper(services => services.AddProfile<MappingProfile>());

            services.AddScoped<IMapper<Employee, EmployeeDetailReponseDto>, EmployeeMapper>();


            // Register application services here
            // Example: services.AddScoped<IExampleService, ExampleService>();

            return services;
        }
    }
}
