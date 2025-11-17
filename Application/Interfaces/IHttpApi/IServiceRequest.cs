using Application.DTOs.External;

namespace Application.Interfaces.IHttpApi
{
    public interface IServiceRequest
    {
        Task<List<ContractResponse>> GetServices(List<int> serviceIds);
    }
}
