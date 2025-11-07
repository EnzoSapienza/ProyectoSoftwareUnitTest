using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces.IMappers
{
    public interface IEventTaskMapper
    {
        Task<EventTask> GetEventTaskEntity(Guid organizerId, EventTaskRequest request);
        Task<CreateEventTaskResponse> GetCreateEventTaskResponse(EventTask enitity);
        Task<EventTaskResponse> GetEventTaskResponse(EventTask enitity);
        Task<EventTask> UpdateEventTask(EventTask entity, EventTaskUpdate dto);
        Task<EventTask> GetFromBlueprint(TaskBlueprint blueprint, int eventId, DateTime eventDate, Guid organizerId);
    }
}
