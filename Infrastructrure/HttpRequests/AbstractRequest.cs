using Microsoft.Extensions.Logging;
using Refit;
using System.Net;

namespace Infrastructure.HttpRequest
{
    public abstract class AbstractRequest<TSelf>(ILogger<TSelf> logger)
    {
        protected ILogger<TSelf> _logger = logger;


        protected virtual void HandleResponse<T>(ApiResponse<T> response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string? errorBody = null;
                try
                {
                    if (response.Error?.Content != null)
                        errorBody = response.Error.Content;
                }
                catch { /* Ignorar */ }

                _logger.LogError("Error al realizar consulta HTTPS. StatusCode: {StatusCode}, Content: {errorBody}",
                    response.StatusCode, errorBody);
            }
        }

        protected virtual async Task<T?> Fetch<T>(Func<Task<ApiResponse<T>>> action)
        {
            try
            {
                var response = await action();
                HandleResponse(response);
                return response.Content;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
            {
                // En caso de error de red, se evita propagar la excepción
                // El servicio que cosume esta clase debe manejar la ausencia de datos
                this._logger.LogError(ex, "Excepción al realizar consulta HTTPS: {Message}", ex.Message);
                return default;
            }
        }
    }
}
