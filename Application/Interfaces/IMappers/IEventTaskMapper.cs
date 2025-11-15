using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces.IMappers
{
    public interface IEventTaskMapper
    {
        Task<EventTask> GetEventTask(Guid organizerId, EventTaskRequest request);
        Task<EventTask> UpdateEventTask(EventTask entity, EventTaskUpdate dto);
        Task<List<EventTask>> GetAllTasks(IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate, Guid organizerId);
        Task<CreateEventTaskResponse> GetCreateEventTaskResponse(EventTask entity);
        Task<List<CreateEventTaskResponse>> GetAllCreateResponses(IList<EventTask> entities);
        Task<EventTaskResponse> GetEventTaskResponse(EventTask enitity);
        Task<DetailedEventTaskResponse> GetDetailedEventTaskResponse(EventTask entity);
    }
}
