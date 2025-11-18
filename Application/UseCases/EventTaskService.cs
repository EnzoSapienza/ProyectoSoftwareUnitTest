using Application.DTOs.EvenTask.Request;
using Application.DTOs.EvenTask.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Domain.Enums;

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
            // TODO: Implementar comprobación de si existe el evento del EventId

            var eventTask = this._mapper.GetEventTask(organizerId, request);
            await this._command.InsertEventTask(eventTask);
            return this._mapper.GetCreateEventTaskResponse(eventTask);
        }

        public async Task<DetailedEventTaskResponse> GetEventTaskById(int id)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El Id debe ser un valor positivo");

            var eventTask = await _query.GetEventTaskById(id)
                ?? throw new ExceptionNotFound("Tarea del evento no encontrada");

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
        public async Task<List<EventTaskResponse>> GetTasksWithFilters(Guid userId, EventTaskFilterRequest filters)
        {

            // Validación de rango de fechas
            if (filters.DueDateFrom.HasValue && filters.DueDateTo.HasValue &&
                filters.DueDateFrom > filters.DueDateTo)
            {
                throw new ExceptionBadRequest("La fecha 'desde' no puede ser mayor que la fecha 'hasta'");
            }

            var tasks = await _query.GetTasksWithFilters(
                userId: userId,
                eventId: filters.EventId,
                dueDateFrom: filters.DueDateFrom,
                dueDateTo: filters.DueDateTo,
                name: filters.Name,
                status: filters.Status,
                orderByDateAsc: filters.OrderByDateAsc);

            if (tasks == null || !tasks.Any())
            {
                return [];
            }


            var responseList = new List<EventTaskResponse>();
            foreach (var task in tasks)
            {
                responseList.Add(_mapper.GetEventTaskResponse(task));
            }

            return responseList;
        }

        // Método existente actualizado para usar el nuevo método de filtros
        public async Task<List<EventTaskResponse>> GetAllTasks(
            Guid userId,
            StatusEnum? status,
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