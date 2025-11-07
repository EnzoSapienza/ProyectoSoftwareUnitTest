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


        public async Task<DetailedEventTaskResponse?> GetById(int id)
        {
            var entity = await _context.EventTasks
                .Include(e => e.Blueprint)
                .Include(e => e.TaskReferences)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity == null)
                return null;

            // Siempre devolver el DTO detallado
            return new DetailedEventTaskResponse
            {
                Id = entity.Id,
                EventId = entity.EventId,
                BlueprintId = entity.BlueprintId,
                Name = entity.Name,
                DueDate = entity.DueDate,
                Status = entity.Status,
                Result = entity.Result,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                Blueprint = entity.Blueprint != null ? new TaskBlueprintResponse
                {
                    Id = entity.Blueprint.Id,
                    Name = entity.Blueprint.Name,
                    Description = entity.Blueprint.Description,
                    AssociatedServiceId = entity.Blueprint.AssociatedServiceId
                } : null,
                TaskReferences = entity.TaskReferences?.Select(tr => new TaskReferenceResponse
                {
                    Id = tr.Id,
                    EntityId = tr.EntityId,
                    EntityType = tr.EntityType,
                    EventTaskId = tr.EventTaskId
                }).ToList()
            };
        }

        public async Task<EventTask?> GetEventTaskById(int id)
        {
            var query = await _context.EventTasks
                .Include(et => et.Blueprint)           // Incluir Blueprint
                .Include(et => et.TaskReferences)      // Incluir TaskReferences
                .FirstOrDefaultAsync(et => et.Id == id); // Usamos FirstOrDefaultAsync para hacerlo asíncrono

            return query;
        }

    }
}
