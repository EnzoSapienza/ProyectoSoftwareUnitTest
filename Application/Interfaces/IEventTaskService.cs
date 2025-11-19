using Application.DTOs.Request.EventTask;
using Application.DTOs.Response.EventTask;

namespace Application.Interfaces
{
    public interface IEventTaskService
    {
        Task<CreateEventTaskResponse> CreateEventTask(Guid organizerId, EventTaskRequest request);

        Task<DetailedEventTaskResponse> GetEventTaskById(int id, Guid organizerId);

        Task<EventTaskResponse> Update(int id, EventTaskUpdate dto);

      
        Task<IEnumerable<EventTaskResponse>> GetAllTasks(Guid userId, EventTaskFilterRequest filters, int organizerRole);
    }
}