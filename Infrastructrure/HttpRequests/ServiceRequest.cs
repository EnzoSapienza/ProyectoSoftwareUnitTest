using Application.DTOs;
using Application.DTOs.External;
using Application.Interfaces.IHttpApi;
using Infrastructure.HttpRequest;
using Microsoft.Extensions.Logging;

namespace Infrastructrure.HttpRequests
{
    public class ServiceRequest(ILogger<ServiceRequest> logger, IServiceApi api) : AbstractRequest<ServiceRequest>(logger), IServiceRequest
    {
        private readonly IServiceApi _api = api;

        public async Task<IdResponse?> GetServiceById(int serviceId)
        {
            _logger.LogInformation("Petición HTTPS para obtener el servicio: {serviceId}", serviceId);
            return await Fetch(async () =>
            {
                return await this._api.GetService(serviceId);
            });
        }

        public async Task<IEnumerable<ContractResponse>> GetServices(IEnumerable<int> serviceIds)
        {
            _logger.LogInformation("Buscando todos los servicios de: {serviceIds}", serviceIds);
            return await Fetch(async () =>
            {
                return await this._api.GetServices(serviceIds);
            }) ?? [];
        }
    }
}
