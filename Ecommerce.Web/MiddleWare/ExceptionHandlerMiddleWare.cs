using Ecommerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.MiddleWare
{
    public class ExceptionHandlerMiddleWare
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleWare> _logger;

        public ExceptionHandlerMiddleWare(RequestDelegate next, ILogger<ExceptionHandlerMiddleWare> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                await HandleNotFoundAsync(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");

                var problemDetails = new ProblemDetails
                {
                    Status = ex switch
                    {
                        NotFoundException _ => StatusCodes.Status404NotFound,
                        _ => 500
                    },
                    Title = "An unexpected error occurred!",
                    Detail = ex.Message,
                    Instance = context.Request.Path
                };

                context.Response.StatusCode = problemDetails.Status.Value;
                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }

        private static async Task HandleNotFoundAsync(HttpContext context)
        {
            if (context.Response.StatusCode == StatusCodes.Status404NotFound &&
                !context.Response.HasStarted)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Resource not found",
                    Detail = $"The EndPoint : '{context.Request.Path}' was not found.",
                    Instance = context.Request.Path
                };

                await context.Response.WriteAsJsonAsync(problemDetails);
            }
        }
    }
}
