using Application.DTOs.Response;
using Application.Interfaces;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructrure.Query
{
    public class EventTaskQuery : IEventTaskQuery
    {
        private readonly TaskDbContext _context;

        public EventTaskQuery(TaskDbContext context)
        {
            _context = context;
        }


        public async Task<EventTask?> GetById(int id)
        {
            var entity = await _context.EventTasks
                .Include(e => e.Blueprint)
                .Include(e => e.TaskReferences)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return entity;
        }

        public async Task<EventTask?> GetEventTaskById(int id)
        {
            var query = await _context.EventTasks
                .Include(et => et.Blueprint)
                .Include(et => et.TaskReferences)
                .FirstOrDefaultAsync(et => et.Id == id);
            return query;
        }

        public async Task<int> GetEventTasksCount(StatusEnum status, int eventId)
        {
            var count = await _context.EventTasks.Where(et => et.Status == status && et.EventId == eventId).CountAsync();
            return count;
        }
    }
}
