using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.Command
{
    public class EventTaskCommand : IEventTaskCommand
    {
        private readonly TaskDbContext _context;

        public EventTaskCommand(TaskDbContext context)
        {
            _context = context;
        }

        public async Task InsertEventTask(Domain.Entities.EventTask eventTask)
        {
            _context.EventTasks.Add(eventTask);

            await _context.SaveChangesAsync();
        }


        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {
            var entity = await _context.EventTasks.FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
                throw new KeyNotFoundException($"EventTask with id {id} not found.");

            // Actualizo los campos permitidos
            entity.Name = dto.Name ?? entity.Name;
            if (dto.DueDate.HasValue)
                entity.DueDate = dto.DueDate.Value;
            entity.Status = dto.Status ?? entity.Status;
            entity.Result = dto.Result ?? entity.Result;
            entity.UpdatedAt = DateTime.UtcNow;

            _context.EventTasks.Update(entity);
            await _context.SaveChangesAsync();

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
    }
}

