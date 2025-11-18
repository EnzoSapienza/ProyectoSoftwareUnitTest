using Application.DTOs.EvenTask.Request;
using Application.DTOs.EvenTask.Response;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IEventTaskService
    {
        Task<CreateEventTaskResponse> CreateEventTask(Guid organizerId, EventTaskRequest request);

        Task<DetailedEventTaskResponse> GetEventTaskById(int id);

        Task<EventTaskResponse> Update(int id, EventTaskUpdate dto);

      
        Task<List<EventTaskResponse>> GetAllTasks(
            Guid userId,
            StatusEnum? status,
            bool orderByDateAsc);
        Task<List<EventTaskResponse>> GetTasksWithFilters(
            Guid userId,
            EventTaskFilterRequest filters);
    }
}