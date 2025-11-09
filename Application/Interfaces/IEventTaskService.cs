using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IEventTaskService
    {
        Task<CreateEventTaskResponse> CreateEventTask(Guid organizerId, EventTaskRequest request);

        Task<DetailedEventTaskResponse> GetEventTaskById(int id);

        Task<EventTaskResponse> Update(int id, EventTaskUpdate dto);

        Task<Decimal> GetTaskProgress(int eventId);
    }
}
