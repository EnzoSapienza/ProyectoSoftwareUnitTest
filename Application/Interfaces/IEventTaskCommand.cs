using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEventTaskCommand
    {
        Task InsertEventTask(EventTask eventTask);

        Task InsertRangeEventTasks(IEnumerable<EventTask> eventTasks);
        Task Update(EventTask eventTask);
    }
}
