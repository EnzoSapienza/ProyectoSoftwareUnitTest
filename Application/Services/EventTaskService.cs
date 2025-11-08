
using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IMappers;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class EventTaskService : IEventTaskService
    {
        private readonly IEventTaskCommand _command;
        private readonly IEventTaskQuery _query;
        private readonly IEventTaskMapper _mapper;

        public EventTaskService(IEventTaskCommand command, IEventTaskQuery query, IEventTaskMapper mapper)
        {
            _command = command;
            _query = query;
            _mapper = mapper;
        }

        public async Task<CreateEventTaskResponse> CreateEventTask(EventTaskRequest request)
        {
            if (request == null)
                throw new ExceptionBadRequest("La Tarea no puede ser nula");
            if (request.DueDate < DateOnly.FromDateTime(DateTime.Now))
                throw new ExceptionBadRequest("La fecha de vencimiento no puede ser en el pasado");
            var eventTask = await this._mapper.GetEventTaskEntity(request);

            await this._command.InsertEventTask(eventTask);

            return await this._mapper.GetCreateEventTaskResponse(eventTask);
        }

        public async Task<EventTaskResponse> GetEventTaskById(int id)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El Id debe ser un valor positivo");
            var eventTask = _query.GetEventTaskById(id);

            if (eventTask == null)
                throw new ExceptionNotFound("Tarea del evento no encontrada");
            var response = await this._mapper.GetEventTaskResponse(eventTask);

            return response;
        }


        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {

            var existing = await _query.GetById(id);
            if (existing == null)
                throw new KeyNotFoundException($"Tarea {id} no encontrada.");
            var updated = await _command.Update(id, dto);
            return updated;
        }

        // Nuevo método para manejar filtros completos
        public async Task<List<EventTaskResponse>> GetTasksWithFilters(
            int userId,
            EventTaskFilterRequest filters)
        {
            if (userId <= 0)
                throw new ExceptionBadRequest("El ID del usuario es inválido (no se pudo descifrar el token).");

            // Validación de rango de fechas
            if (filters.DueDateFrom.HasValue && filters.DueDateTo.HasValue &&
                filters.DueDateFrom > filters.DueDateTo)
            {
                throw new ExceptionBadRequest("La fecha 'desde' no puede ser mayor que la fecha 'hasta'");
            }

            var tasks = await _query.GetTasksWithFilters(
                userId: userId,
                eventId: filters.EventId,
                blueprintId: filters.BlueprintId,
                dueDateFrom: filters.DueDateFrom,
                dueDateTo: filters.DueDateTo,
                name: filters.Name,
                status: filters.Status,
                orderByDateAsc: filters.OrderByDateAsc);

            if (tasks == null || !tasks.Any())
            {
                return new List<EventTaskResponse>();
            }


            var responseList = new List<EventTaskResponse>();
            foreach (var task in tasks)
            {
                responseList.Add(await _mapper.GetEventTaskResponse(task));
            }

            return responseList;
        }

        // Método existente actualizado para usar el nuevo método de filtros
        public async Task<List<EventTaskResponse>> GetAllTasks(
            int userId,
            string? status,
            bool orderByDateAsc)
        {
            var filters = new EventTaskFilterRequest
            {
                Status = status,
                OrderByDateAsc = orderByDateAsc
            };

            return await GetTasksWithFilters(userId, filters);
        }
    }
}