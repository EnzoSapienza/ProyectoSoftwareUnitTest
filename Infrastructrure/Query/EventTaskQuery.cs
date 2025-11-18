using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Enums;
using Application.DTOs.EvenTask.Request;

namespace Infrastructrure.Query
{
    public class EventTaskQuery(TaskDbContext context) : IEventTaskQuery
    {
        private readonly TaskDbContext _context = context;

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

        public async Task<IEnumerable<EventTask>> GetTasks(Guid userId, EventTaskFilterRequest filter)
        {
            return await FilterTasks(filter)
                .Where(t => t.OrganizerId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<EventTask>> GetTasks(EventTaskFilterRequest filter)
        {
            return await FilterTasks(filter).ToListAsync();
        }

        private IQueryable<EventTask> FilterTasks(EventTaskFilterRequest filter)
        {
            var query = this._context.EventTasks
                .AsNoTracking()
                .AsQueryable();

            if (filter.EventId.HasValue)
                query = query.Where(t => t.EventId == filter.EventId);

            if (!string.IsNullOrEmpty(filter.Name))
                query = query.Where(t => t.Name.Contains(filter.Name));

            if (filter.DueDateFrom.HasValue)
                query = query.Where(t => t.DueDate >= filter.DueDateFrom);
            if (filter.DueDateTo.HasValue)
                query = query.Where(t => t.DueDate >= filter.DueDateTo);

            if (filter.Status.HasValue)
                query = query.Where(t => t.Status == filter.Status);

            if (filter.OrderByDateAsc)
                query = query.OrderBy(t => t.DueDate);

            return query;
        }
    }
}