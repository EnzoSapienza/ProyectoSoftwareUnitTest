using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Services
{
    public class EventTaskService : IEventTaskService
    {
        private readonly IEventTaskCommand _command;
        private readonly IEventTaskQuery _query;

        public EventTaskService(IEventTaskCommand command, IEventTaskQuery query)
        {
            _command = command;
            _query = query;
        }

        public async Task<CreateEventTaskResponse> CreateEventTask(EventTaskRequest request)
        {
            if (request == null)
                throw new ExceptionBadRequest("La Tarea no puede ser nula");

            if (request.DueDate < DateOnly.FromDateTime(DateTime.Now))
                throw new ExceptionBadRequest("La fecha de vencimiento no puede ser en el pasado");

            //Validaciones de negocio a implementar ?
            //Evento no existe
            //TaskBlueprint no existe

            var eventTask = new EventTask
            {
                EventId = request.EventId,
                BlueprintId = request.BlueprintId,
                Name = request.Name,
                DueDate = request.DueDate,
                Status = request.Status,
                Result = request.Result,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await this._command.InsertEventTask(eventTask);

            return DTOCreateResponse(eventTask);
        }

        public async Task<EventTaskResponse> GetEventTaskById(int id)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El Id debe ser un valor positivo");

            var eventTask = _query.GetEventTaskById(id);

            if (eventTask == null)
                throw new ExceptionNotFound("Tarea del evento no encontrada");

            var response = DTOResponse(eventTask);

            return response;
        }


        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {
            // Primero verificar si existe
            var existing = await _query.GetById(id);
            if (existing == null)
                throw new KeyNotFoundException($"EventTask with id {id} not found.");

            // Actualizar usando el Command
            var updated = await _command.Update(id, dto);
            return updated;
        }

        public CreateEventTaskResponse DTOCreateResponse(EventTask eventTask)
        {
            return new CreateEventTaskResponse
            {
                Id = eventTask.Id,                      
                EventId = eventTask.EventId,
                BlueprintId = eventTask.BlueprintId,
                Name = eventTask.Name,
                DueDate = eventTask.DueDate
            };
        }

        public EventTaskResponse DTOResponse(EventTask eventTask)
        {
            return new EventTaskResponse
            {
                Id = eventTask.Id,
                EventId = eventTask.EventId,
                BlueprintId = eventTask.BlueprintId,
                Name = eventTask.Name,
                DueDate = eventTask.DueDate,
                Status = eventTask.Status,
                CreatedAt = eventTask.CreatedAt,
                UpdatedAt = eventTask.UpdatedAt,
                Result = eventTask.Result
            };
        }
    }
}
