using Application.Exceptions;
using Application.Interfaces;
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
            catch (ExceptionBadRequest ex)
            {
                await Handle(context, 400, ex.Message);
            }
            catch (ExceptionConflict ex)
            {
                await Handle(context, 409, ex.Message);
            }
            catch (ExceptionNotFound ex)
            {
                await Handle(context, 404, ex.Message);
            }
            catch (Exception ex)
            {
                await Handle(context, 500, "Error interno del servidor");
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
