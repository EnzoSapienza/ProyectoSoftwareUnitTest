using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infrastructrure.Command
{
    public class EventTaskCommand : IEventTaskCommand
    {
        private readonly TaskDbContext _context;

        public EventTaskCommand(TaskDbContext context)
        {
            _context = context;
        }

        public async Task InsertEventTask(EventTask eventTask)
        {
            _context.EventTasks.Add(eventTask);
            await _context.SaveChangesAsync();
        }

        public async Task InsertRangeEventTasks(IEnumerable<EventTask> eventTasks)
        {
            _context.EventTasks.AddRange(eventTasks);
            await _context.SaveChangesAsync();
        }


        public async Task Update(EventTask entity)
        {

            _context.EventTasks.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}

