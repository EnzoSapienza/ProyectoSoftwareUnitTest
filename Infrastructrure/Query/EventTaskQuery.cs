using Application.DTOs.Response;
using Application.Interfaces;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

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
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            return entity;
        }

        public async Task<EventTask?> GetEventTaskById(int id)
        {
            var query = await _context.EventTasks
                .FirstOrDefaultAsync(et => et.Id == id);
            return query;
        }

    }
}
