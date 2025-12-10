using MediDocPortal.Domain.Exceptions;
using MediDocPortal.API.Models;
using System.Text.Json;

namespace MediDocPortal.API.Middlewares
{
    public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next.Invoke(context);
            }
            catch (NotFoundException ex)
            {
                logger.LogWarning(ex, ex.Message);
                await WriteResponseAsync(context, StatusCodes.Status404NotFound, "Resource not found", new ApiError
                {
                    Code = "not_found",
                    Detail = ex.Message,
                    TraceId = context.TraceIdentifier
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred", new ApiError
                {
                    Code = "internal_error",
                    Detail = null,
                    TraceId = context.TraceIdentifier
                });
            }
        }

        private static async Task WriteResponseAsync(HttpContext context, int statusCode, string message, ApiError error)
        {
            var response = ApiResponse<object>.Fail(message, error);
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
