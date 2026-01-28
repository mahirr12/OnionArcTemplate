using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Serilog;

namespace MHS.OnionArcTemplate.WebAPI.ExceptionHandlers
{

    internal sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly ProblemDetailsFactory _problemDetailsFactory;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            ProblemDetailsFactory problemDetailsFactory)
        {
            _logger = logger;
            _problemDetailsFactory = problemDetailsFactory;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problemDetails = _problemDetailsFactory.CreateProblemDetails(
                httpContext,
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Server Error",
                detail: "Something went wrong",
                instance: httpContext.Request.Path
            );

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var problemJson = JsonSerializer.Serialize(problemDetails, jsonOptions);

            _logger.LogError(exception, "Unhandled exception: {Message} | ProblemDetails: {ProblemDetailsJson}", exception.Message, problemJson);
           

            httpContext.Response.ContentType = "application/problem+json";
            httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsync(problemJson, cancellationToken);

            return true;
        }
    }

}
