using Application.DTOs.Response;

namespace Application.Interfaces.IHttpApi
{
    public interface IEventRequest
    {
        Task<EventResponse?> GetEvent(int id);
        Task<EventTypeResponse?> GetEventType(int id);
    }
}
