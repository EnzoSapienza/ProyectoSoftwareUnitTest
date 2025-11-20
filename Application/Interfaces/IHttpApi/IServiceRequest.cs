using Application.DTOs;
using Application.DTOs.External;

namespace Application.Interfaces.IHttpApi
{
    public interface IServiceRequest
    {
        Task<IdResponse?> GetServiceById(int serviceId);
        Task<IEnumerable<ContractResponse>> GetServices(IEnumerable<int> serviceIds);
    }
}
