using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEventTaskCommand
    {
        Task InsertEventTask(EventTask eventTask);

        Task InsertRangeEventTasks(IList<EventTask> eventTasks);
        Task Update(EventTask eventTask);
    }
}
