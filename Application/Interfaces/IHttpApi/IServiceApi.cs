using Application.DTOs.External;
using Refit;

namespace Application.Interfaces.IHttpApi
{
    public interface IServiceApi
    {
        [Get("/Service")]
        Task<ApiResponse<List<ContractResponse>>> GetServices([Body] List<int> request);
    }
}
