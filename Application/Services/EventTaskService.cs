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
using Application.Interfaces.IMappers;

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

            //Validaciones de negocio a implementar ?
            //Evento no existe
            //TaskBlueprint no existe

            var eventTask = await this._mapper.GetEventTaskEntity(request);

            await this._command.InsertEventTask(eventTask);

            return await this._mapper.GetCreateEventTaskResponse(eventTask);
        }

        public async Task<DetailedEventTaskResponse> GetEventTaskById(int id)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El Id debe ser un valor positivo");

            var eventTask = await _query.GetEventTaskById(id);

            if (eventTask == null)
                throw new ExceptionNotFound("Tarea del evento no encontrada");

            // Siempre devolver el DTO detallado
            var response = await this._mapper.GetDetailedEventTaskResponse(eventTask);
            return response;
        }


        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {
            // Primero verificar si existe
            var existing = await _query.GetById(id);
            if (existing == null)
                throw new KeyNotFoundException($"Tarea {id} no encontrada.");

            // Actualizar usando el Command
            var updated = await _command.Update(id, dto);
            return updated;
        }
    }
}
