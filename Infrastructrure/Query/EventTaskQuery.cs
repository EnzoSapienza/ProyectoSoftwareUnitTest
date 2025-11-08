// Infrastructrure/Query/EventTaskQuery.cs
using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs.Response;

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

        public EventTask?
        GetEventTaskById(int id)
        {
            var query = _context.EventTasks
                .FirstOrDefault(et => et.Id == id);
            return query;
        }

        // Nuevo método para manejar todos los filtros
        public async Task<List<EventTask>> GetTasksWithFilters(
            int userId,
            int? eventId,
            int? blueprintId,
            DateOnly? dueDateFrom,
            DateOnly? dueDateTo,
            string? name,
            string? status,
            bool orderByDateAsc)
        {
            var query = _context.EventTasks
                .AsNoTracking()
                .AsQueryable();


            // Filtro por EventId
            if (eventId.HasValue)
            {
                query = query.Where(et => et.EventId == eventId.Value);
            }

            // Filtro por BlueprintId
            if (blueprintId.HasValue)
            {
                query = query.Where(et => et.BlueprintId == blueprintId.Value);
            }

            // Filtro por rango de fechas
            if (dueDateFrom.HasValue)
            {
                query = query.Where(et => et.DueDate >= dueDateFrom.Value);
            }

            if (dueDateTo.HasValue)
            {
                query = query.Where(et => et.DueDate <= dueDateTo.Value);
            }

            // Filtro por nombre (búsqueda parcial)
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(et => et.Name.Contains(name));
            }

            // Filtro por status
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(et => et.Status == status);
            }

            // Ordenamiento por fecha de expiración (Due_Date)
            if (orderByDateAsc)
            {
                query = query.OrderBy(et => et.DueDate);
            }
            else
            {
                query = query.OrderByDescending(et => et.DueDate);
            }

            return await query.ToListAsync();
        }

        
        public async Task<List<EventTask>> GetAllTasksByUserId(
            int userId,
            string? status,
            bool orderByDateAsc)
        {
            return await GetTasksWithFilters(
                userId: userId,
                eventId: null,
                blueprintId: null,
                dueDateFrom: null,
                dueDateTo: null,
                name: null,
                status: status,
                orderByDateAsc: orderByDateAsc);
        }
    }
}