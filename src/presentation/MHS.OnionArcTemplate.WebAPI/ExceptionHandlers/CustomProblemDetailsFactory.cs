using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace MHS.OnionArcTemplate.WebAPI.ExceptionHandlers
{
    public class CustomProblemDetailsFactory : ProblemDetailsFactory
    {
        private readonly ApiBehaviorOptions _options;

        public CustomProblemDetailsFactory(IOptions<ApiBehaviorOptions> options)
        {
            _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        public override ProblemDetails CreateProblemDetails(HttpContext httpContext, int? statusCode = null,
            string? title = null, string? type = null, string? detail = null, string? instance = null)
        {
            statusCode ??= 500;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title ?? "An error occurred",
                Type = type,
                Detail = detail,
                Instance = instance ?? httpContext.Request.Path
            };

            AddCustomExtensions(httpContext, problemDetails);

            return problemDetails;
        }

        public override ValidationProblemDetails CreateValidationProblemDetails(HttpContext httpContext,
            ModelStateDictionary modelStateDictionary, int? statusCode = null,
            string? title = null, string? type = null, string? detail = null, string? instance = null)
        {
            statusCode ??= 400;

            var problemDetails = new ValidationProblemDetails(modelStateDictionary)
            {
                Status = statusCode,
                Type = type,
                Title = title ?? "Validation failed",
                Detail = detail,
                Instance = instance ?? httpContext.Request.Path
            };

            AddCustomExtensions(httpContext, problemDetails);

            return problemDetails;
        }

        private void AddCustomExtensions(HttpContext httpContext, ProblemDetails problemDetails)
        {
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

            if (_options.SuppressMapClientErrors == false)
            {
                problemDetails.Extensions["environment"] = httpContext.RequestServices
                    .GetRequiredService<IHostEnvironment>().EnvironmentName;
            }
        }
    }
}
