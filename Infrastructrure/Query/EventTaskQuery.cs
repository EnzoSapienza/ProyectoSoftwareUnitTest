using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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


        public async Task<EventTaskResponse?> GetById(int id)
        {
            var entity = await _context.EventTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity == null)
                return null;

            return new EventTaskResponse
            {
                Id = entity.Id,
                EventId = entity.EventId,
                BlueprintId = entity.BlueprintId,
                Name = entity.Name,
                DueDate = entity.DueDate,
                Status = entity.Status,
                Result = entity.Result,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public EventTask? GetEventTaskById(int id)
        {
            var query = _context.EventTasks
                .FirstOrDefault(et => et.Id == id);
            //Por el momento no se incluyen las relaciones con BluePrint 
            return query;
        }

    }
}
