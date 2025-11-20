using Application.DTOs.External;
using Application.DTOs;
using Refit;

namespace Application.Interfaces.IHttpApi
{
    public interface IServiceApi
    {
        [Get("/Service/{id}")]
        Task<ApiResponse<IdResponse?>> GetService(int id);

        [Get("/Service")]
        Task<ApiResponse<IEnumerable<ContractResponse>>> GetServices([Body] IEnumerable<int> request);
    }
}
