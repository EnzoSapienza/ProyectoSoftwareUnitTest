using Application.DTOs.External;
using Application.Interfaces.IHttpApi;
using Infrastructure.HttpRequest;
using Microsoft.Extensions.Logging;

namespace Infrastructrure.HttpRequests
{
    public class ServiceRequest : AbstractRequest<ServiceRequest>, IServiceRequest
    {
        private readonly IServiceApi _api;

        public ServiceRequest(ILogger<ServiceRequest> logger, IServiceApi api) : base(logger) => this._api = api;

        public async Task<List<ContractResponse>> GetServices(List<int> serviceIds)
        {
            return await Fetch(async () =>
            {
                return await this._api.GetServices(serviceIds);
            }) ?? [];
        }
    }
}
