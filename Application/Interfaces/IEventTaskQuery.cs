using Application.DTOs.Response;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IEventTaskQuery
    {
        Task<EventTask?> GetById(int id);

        Task<EventTask?> GetEventTaskById(int id);

        Task<int> GetEventTasksCount(StatusEnum status, int eventId);

        Task<List<EventTask>> GetAllTasksByUserId(Guid userId, StatusEnum? status, bool orderByDateAsc);

        Task<List<EventTask>> GetTasksWithFilters(Guid userId, int? eventId, DateOnly? dueDateFrom, DateOnly? dueDateTo, string? name, StatusEnum? status, bool orderByDateAsc);
    }
}
