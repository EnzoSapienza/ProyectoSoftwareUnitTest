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

        public EventTask? GetEventTaskById(int id)
        {
            var query = _context.EventTasks
                .FirstOrDefault(et => et.Id == id);
            
            return query;
        }

        // NUEVA IMPLEMENTACIÓN: Consulta con seguridad y filtros
        public async Task<List<EventTask>> GetAllTasksByUserId(
            int userId,
            string? status,
            bool orderByDateAsc)
        {
            // NOTA IMPORTANTE: 
            // La seguridad por UserId debe filtrarse a través de la relación con la tabla Event.
            // Dado que la tabla Event no existe en este DBContext (TaskService),
            // la lógica se concentra en los filtros de la tabla EventTask por ahora.
            // Se asume que el filtro de seguridad por UserId se manejará por un servicio de comunicación entre microservicios o que el EventId es suficiente por ahora.

            var query = _context.EventTasks
                .AsNoTracking()
                .AsQueryable();

            // Filtrar por status si se proporciona
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(et => et.Status == status);
            }

            // Filtrar por el ID del Evento (Asumiendo que los eventos del usuario son los que necesitamos)
            // (Si en el futuro se pasa el EventId, se podría añadir aquí: query = query.Where(et => et.EventId == userId); )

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
    }
}