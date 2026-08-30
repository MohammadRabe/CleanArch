using FluentValidation;
using System.Text.Json;

namespace CleanArch.Api.Middleware
{
    public sealed class ValidationExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ValidationExceptionMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (ValidationException exception)
            {
                context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
                context.Response.ContentType = "application/json";
                Dictionary<string, IEnumerable<string>> errors = exception.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(grp => grp.ErrorMessage));
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    StatusCode = context.Response.StatusCode,
                    IsSuccess = false,
                    Message = "Validation failed",
                    Errors = errors
                }));
            }
        }
    }
}
