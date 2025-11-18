using Application.DTOs.EvenTask.Request;
using Application.DTOs.EvenTask.Response;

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