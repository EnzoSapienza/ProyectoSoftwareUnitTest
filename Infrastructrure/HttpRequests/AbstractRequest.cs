using Microsoft.Extensions.Logging;
using Refit;

namespace Infrastructure.HttpRequest
{
    public abstract class AbstractRequest<TSelf>(ILogger<TSelf> logger)
    {
        protected ILogger<TSelf> _logger = logger;


        protected virtual async Task HandleResponse<T>(ApiResponse<T> response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string? errorBody = null;
                try
                {
                    if (response.Error?.Content != null)
                        errorBody = response.Error.Content; // Fixed: Removed ReadAsStringAsync as Content is already a string
                }
                catch { /* ignore */ }

                _logger.LogError("Error al realizar consulta HTTPS. StatusCode: {StatusCode}, Content: {Content}",
                    response.StatusCode, errorBody);

                if ((int)response.StatusCode == 401 || (int)response.StatusCode == 403)
                {
                    throw new UnauthorizedAccessException("Token inválido o expirado");
                }

                throw new ApplicationException($"Error al realizar consulta HTTPS. StatusCode: {response.StatusCode}. Contenido: {errorBody}");
            }
        }

        protected virtual async Task<T?> Fetch<T>(Func<Task<ApiResponse<T>>> action)
        {
            try
            {
                var response = await action();
                await HandleResponse(response);
                return response.Content;
            }
            catch (ApiException ex) when ((int)ex.StatusCode == 401 || (int)ex.StatusCode == 403)
            {
                _logger.LogError(ex, "Token inválido o expirado");
                throw new UnauthorizedAccessException("Token inválido o expirado", ex);
            }
            catch (ApiException ex) when ((int)ex.StatusCode == 404)
            {
                _logger.LogError(ex, "Consulta no encontrada");
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al realizar consulta HTTPS");
                throw;
            }
        }
    }
}
