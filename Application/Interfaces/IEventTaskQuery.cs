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
    }
}
