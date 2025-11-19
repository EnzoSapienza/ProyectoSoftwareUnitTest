using Domain.Entities;
using Domain.Enums;
using Application.DTOs.Request.EventTask;

namespace Application.Interfaces
{
    public interface IEventTaskQuery
    {
        Task<EventTask?> GetById(int id);

        Task<EventTask?> GetEventTaskById(int id);

        Task<int> GetEventTasksCount(StatusEnum status, int eventId);

        Task<IEnumerable<EventTask>> GetTasks(Guid userId, EventTaskFilterRequest filter);
        Task<IEnumerable<EventTask>> GetTasks(EventTaskFilterRequest filter);
    }
}
