using Application.DTOs.Request.EventTask;
using Application.DTOs.Response.EventTask;
using Domain.Entities;

namespace Application.Interfaces.IMappers
{
    public interface IEventTaskMapper
    {
        EventTask  GetEventTask(Guid organizerId, EventTaskRequest request);
        EventTask UpdateEventTask(EventTask entity, EventTaskUpdate dto);
        IEnumerable<EventTask> GetAllTasks(IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate, Guid organizerId);
        CreateEventTaskResponse GetCreateEventTaskResponse(EventTask entity);
        IEnumerable<CreateEventTaskResponse> GetAllCreateResponses(IEnumerable<EventTask> entities);
        EventTaskResponse GetEventTaskResponse(EventTask enitity);
        IEnumerable<EventTaskResponse> GetAllResponses(IEnumerable<EventTask> tasks);
        DetailedEventTaskResponse GetDetailedEventTaskResponse(EventTask entity);
    }
}
