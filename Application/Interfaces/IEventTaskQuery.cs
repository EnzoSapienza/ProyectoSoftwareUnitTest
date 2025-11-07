using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEventTaskQuery
    {
        Task<EventTask?> GetById(int id);

        Task<EventTask?> GetEventTaskById(int id);
    }
}
