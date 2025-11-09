using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IMappers;
using Domain.Enums;

namespace Application.UseCases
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

        public async Task<CreateEventTaskResponse> CreateEventTask(Guid organizerId,EventTaskRequest request)
        {
            if (request.DueDate < DateTime.Now)
                throw new ExceptionBadRequest("La fecha de vencimiento no puede ser en el pasado");

            // TODO: Implementar comprobación de si existe el evento del EventId

            var eventTask = await this._mapper.GetEventTaskEntity(organizerId,request);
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
            return await this._mapper.GetDetailedEventTaskResponse(eventTask);
        }

        public async Task<decimal> GetTaskProgress(int eventId)
        {
            var taskProgressCount = await _query.GetEventTasksCount(StatusEnum.EnProgreso, eventId);
            var taskCompletedCount = await _query.GetEventTasksCount(StatusEnum.Completada, eventId);

            if (taskCompletedCount == 0)
            {   
                return 0;
            }

            var percentage = (decimal)taskCompletedCount / (taskProgressCount + taskCompletedCount);

            return percentage;
        }

        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {
            // Primero verificar si existe
            var entity = await _query.GetById(id);
            if (entity == null)
                throw new KeyNotFoundException($"Tarea {id} no encontrada.");

            entity = await this._mapper.UpdateEventTask(entity, dto);

            // Actualizar usando el Command
            await _command.Update(entity);

            return await this._mapper.GetEventTaskResponse(entity);
        }
    }
}
