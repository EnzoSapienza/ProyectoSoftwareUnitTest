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
