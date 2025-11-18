using Application.DTOs;
using Application.DTOs.External;

namespace Application.Interfaces.IHttpApi
{
    public interface IEventRequest
    {
        Task<EventResponse?> GetEvent(int id);
        Task<IdResponse?> GetEventType(int id);
    }
}
