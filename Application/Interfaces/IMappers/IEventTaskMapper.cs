using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces.IMappers
{
    public interface IEventTaskMapper
    {
        Task<EventTask> GetEventTaskEntity(Guid organizerId, EventTaskRequest request);
        Task<CreateEventTaskResponse> GetCreateEventTaskResponse(EventTask entity);
        Task<EventTaskResponse> GetEventTaskResponse(EventTask enitity);
        Task<List<CreateEventTaskResponse>> GetAllCreateResponses(IList<EventTask> entities);
        Task<EventTask> UpdateEventTask(EventTask entity, EventTaskUpdate dto);
        Task<List<EventTask>> GetFromBlueprints(IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate, Guid organizerId);
        Task<DetailedEventTaskResponse> GetDetailedEventTaskResponse(EventTask entity);
    }
}
