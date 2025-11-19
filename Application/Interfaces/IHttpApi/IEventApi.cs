using Application.DTOs;
using Application.DTOs.External;
using Refit;

namespace Application.Interfaces.IHttpApi
{
    public interface IEventApi
    {
        [Get("/Event/{id}")]
        Task<ApiResponse<EventResponse>> GetEvent(int id, [Query] IEnumerable<string> extend);

        [Get("/EventType/{id}")]
        Task<ApiResponse<IdResponse>> GetEventType(int id);
    }
}
