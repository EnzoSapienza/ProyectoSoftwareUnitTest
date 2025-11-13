using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs.Response;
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

        // Nuevo método para manejar todos los filtros
        public async Task<List<EventTask>> GetTasksWithFilters(Guid userId, int? eventId, DateOnly? dueDateFrom, DateOnly? dueDateTo, string? name, StatusEnum? status, bool orderByDateAsc)
        {
            var query = _context.EventTasks
                .AsNoTracking()
                .AsQueryable();

            // Filtro por EventId
            if (eventId.HasValue)
            {
                query = query.Where(et => et.EventId == eventId.Value);
            }

            // Filtro por rango de fechas
            if (dueDateFrom.HasValue)
            {
                var dueDateFromDateTime = dueDateFrom.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(et => et.DueDate >= dueDateFromDateTime);
            }

            if (dueDateTo.HasValue)
            {
                var dueDateToDateTime = dueDateTo.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(et => et.DueDate <= dueDateToDateTime);
            }

            // Filtro por nombre (búsqueda parcial)
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(et => et.Name.Contains(name));
            }

            // Filtro por status
            if (status.HasValue)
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

        
        public async Task<List<EventTask>> GetAllTasksByUserId(Guid userId, StatusEnum? status, bool orderByDateAsc)
        {
            return await GetTasksWithFilters(
                userId: userId,
                eventId: null,
                dueDateFrom: null,
                dueDateTo: null,
                name: null,
                status: status,
                orderByDateAsc: orderByDateAsc);
        }
    }
}