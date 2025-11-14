using Application.DTOs.External;
using Refit;

namespace Application.Interfaces.IHttpApi
{
    public interface IServiceApi
    {
        [Get("/Service")]
        Task<ApiResponse<List<ServiceResponse>>> GetServices([Body] List<int> request);
    }
}
