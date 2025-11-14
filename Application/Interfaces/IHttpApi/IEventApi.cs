using Application.DTOs.Response;
using Refit;

namespace Application.Interfaces.IHttpApi
{
    public interface IEventApi
    {
        [Get("/Event/{id}")]
        Task<ApiResponse<EventResponse>> GetEvent(int id);

        [Get("/EventType/{id}")]
        Task<ApiResponse<EventTypeResponse>> GetEventType(int id);
    }
}
