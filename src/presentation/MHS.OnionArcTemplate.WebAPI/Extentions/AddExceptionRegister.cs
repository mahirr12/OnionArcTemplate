using MHS.OnionArcTemplate.WebAPI.ExceptionHandlers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace MHS.OnionArcTemplate.WebAPI.Extentions
{
    public static class AddExceptionRegister
    {
        public static IServiceCollection AddExceptionService(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddSingleton<ProblemDetailsFactory, CustomProblemDetailsFactory>();
            services.AddExceptionHandler<BadRequestExceptionHandler>();
            services.AddExceptionHandler<NotFoundExceptionHandler>();
            services.AddExceptionHandler<GlobalExceptionHandler>();

            return services;
        }
    }
}
