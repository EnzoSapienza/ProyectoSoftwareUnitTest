using Application.DTOs.Request.EventTask;
using Application.DTOs.Response.EventTask;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;

namespace Application.UseCases
{
    public class EventTaskService(
        IEventTaskCommand command,
        IEventTaskQuery query,
        IEventTaskMapper mapper,
        IEventRequest eventRequest) : IEventTaskService
    {
        private readonly IEventTaskCommand _command = command;
        private readonly IEventTaskQuery _query = query;
        private readonly IEventTaskMapper _mapper = mapper;
        private readonly IEventRequest _eventRequest = eventRequest;

        public async Task<CreateEventTaskResponse> CreateEventTask(Guid organizerId, EventTaskRequest request)
        {
            if (request.DueDate < DateTime.Now)
                throw new ExceptionBadRequest("La fecha de vencimiento no puede ser en el pasado");

            var eventResponse = await this._eventRequest.GetEvent(request.EventId)
                ?? throw new ExceptionNotFound("Evento no encontrado");

            if (eventResponse.OrganizerId != organizerId)
                throw new ExceptionForbidden("El usuario no tiene permisos sobre el evento.");

            var eventTask = this._mapper.GetEventTask(organizerId, request);
            await this._command.InsertEventTask(eventTask);
            return this._mapper.GetCreateEventTaskResponse(eventTask);
        }

        public async Task<DetailedEventTaskResponse> GetEventTaskById(int id, Guid organizerId)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El Id debe ser un valor positivo");

            var eventTask = await _query.GetEventTaskById(id)
                ?? throw new ExceptionNotFound("Tarea del evento no encontrada");

            if (eventTask.OrganizerId != organizerId)
                throw new ExceptionForbidden("El usuario no tiene permisos sobre la tarea.");

            // Siempre devolver el DTO detallado 
            return this._mapper.GetDetailedEventTaskResponse(eventTask);
        }

        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {
            // Primero verificar si existe
            var entity = await _query.GetById(id)
                ?? throw new KeyNotFoundException($"Tarea {id} no encontrada.");

            entity = this._mapper.UpdateEventTask(entity, dto);

            // Actualizar usando el Command
            await _command.Update(entity);

            return this._mapper.GetEventTaskResponse(entity);
        }

        // Nuevo método para manejar filtros completos
        public async Task<IEnumerable<EventTaskResponse>> GetAllTasks(Guid userId, EventTaskFilterRequest filter, int organizerRole)
        {
            var tasks = (organizerRole == 2) ?
                await _query.GetTasks(filter) :
                await _query.GetTasks(userId, filter);

            return _mapper.GetAllResponses(tasks);
        }

    }
}