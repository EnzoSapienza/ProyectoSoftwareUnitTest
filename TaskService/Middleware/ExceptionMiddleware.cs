using Application.Exceptions;
using System.Text.Json;

namespace Template.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AbstractException ex)
            {
                await Handle(context, ex.StatusCode, ex.Message);
            }
            catch (Exception ex)
            {
                await Handle(context, 500, "Error interno del servidor: " + ex.Message);
            }
        }

        private async Task Handle(HttpContext context, int statusCode, string mensaje)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var error = new ApiError { Message = mensaje };
            var json = JsonSerializer.Serialize(error);

            await context.Response.WriteAsync(json);
        }
    }
}
