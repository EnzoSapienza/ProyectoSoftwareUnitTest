using Application.DTOs;
using Application.DTOs.Blueprint.Request;
using Application.DTOs.Blueprint.Response;
using Application.DTOs.EvenTask.Response;
using Application.DTOs.External;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Domain.Entities;

namespace Application.UseCases
{
    public class BlueprintService(
        IBlueprintQuery query,
        IBlueprintCommand command,
        IBlueprintMapper mapper,
        IEventTaskCommand taskCommand,
        IEventTaskMapper taskMapper,
        IEventRequest eventRequest,
        IServiceRequest serviceRequest) : IBlueprintService
    {
        private readonly IBlueprintQuery _query = query;
        private readonly IBlueprintCommand _command = command;
        private readonly IBlueprintMapper _mapper = mapper;
        private readonly IEventTaskCommand _taskCommand = taskCommand;
        private readonly IEventTaskMapper _taskMapper = taskMapper;
        private readonly IEventRequest _eventRequest = eventRequest;
        private readonly IServiceRequest _serviceRequest = serviceRequest;

        public async Task<IEnumerable<IdResponse>> CreateEventBlueprint(CreateBlueprintRequest request, int userRole)
        {
            if (userRole != 2)
                throw new ExceptionBadRequest("Sólo los administradores pueden crear blueprints.");

            _ = await this._eventRequest.GetEventType(request.AssociatedResourceId)
                ?? throw new ExceptionNotFound("Tipo de evento no encontrado");

            var blueprints = this._mapper.GetAllEventBlueprints(request);
            await this._command.AddRangeAsync(blueprints);
            return this._mapper.GetAllCreateResponses(blueprints);
        }


        public async Task<IEnumerable<IdResponse>> CreateServiceBlueprint(CreateBlueprintRequest request, int userRole)
        {
            if (userRole != 2)
                throw new ExceptionBadRequest("Sólo los administradores pueden crear blueprints.");

            _ = await this._serviceRequest.GetServiceById(request.AssociatedResourceId)
                ?? throw new ExceptionNotFound("Servicio no encontrado");

            var blueprints = this._mapper.GetAllServiceBlueprints(request);
            await this._command.AddRangeAsync(blueprints);
            return this._mapper.GetAllCreateResponses(blueprints);
        }


        public async Task<IEnumerable<CreateEventTaskResponse>> CreateTasks(Guid organizerId, TaskByBlueprintRequest request)
        {
            var eventResponse = await this._eventRequest.GetEvent(request.EventId);

            if (eventResponse == null)
                throw new ExceptionNotFound("El evento especificado no se encontró.");

            if (eventResponse.OrganizerId != organizerId)
                throw new ExceptionBadRequest("El evento no le pertenece al usuario.");

            List<CreateEventTaskResponse> tasks = [];

            if (eventResponse.Contracts.Count > 0)
            {
                var serviceIds = eventResponse.Contracts.Select(s => s.ServiceId).ToList();
                var serviceBlueprints = await this._query.GetServiceBlueprints(serviceIds, request.EventId);
                tasks.AddRange(await CreateTasksFromBlueprints(organizerId, serviceBlueprints, eventResponse));
            }

            var typeBlueprints = await this._query.GetServiceBlueprints(eventResponse.EventType.Id, request.EventId);
            tasks.AddRange(await CreateTasksFromBlueprints(organizerId, typeBlueprints, eventResponse));

            return tasks;
        }

        public async Task<IEnumerable<TaskBlueprintResponse>> GetEventBlueprints(int eventTypeId)
        {
            if (eventTypeId <= 0)
                throw new ExceptionBadRequest("El ID del tipo de evento es inválido.");

            var blueprints = await this._query.GetEventBlueprints(eventTypeId);
            return this._mapper.GetAllTaskBlueprintResponse(blueprints);
        }

        public async Task<IEnumerable<TaskBlueprintResponse>> GetServiceBlueprints(int serviceIds)
        {
            if (serviceIds <= 0)
                throw new ExceptionBadRequest("El ID del tipo de servicio es inválido.");

            var blueprints = await this._query.GetServiceBlueprints(serviceIds);
            return this._mapper.GetAllTaskBlueprintResponse(blueprints);
        }

        public async Task UpdateBlueprint(int id, UpdateBlueprintRequest request, int userRole)
        {
            if (userRole != 2)
                throw new ExceptionForbidden("Se requieren permisos de administrador.");

            var blueprint = await this._query.GetBlueprint(id)
                ?? throw new ExceptionNotFound("Blueprint no encontrado");

            blueprint = this._mapper.UpdateBlueprint(blueprint, request);

            await this._command.SaveChanges();
        }

        // Nota: IEnumerable<T> para evitar problemas de invariancia con List<T>
        private async Task<IEnumerable<CreateEventTaskResponse>> CreateTasksFromBlueprints(Guid organizerId, IEnumerable<TaskBlueprint> blueprints, EventResponse eventResponse)
        {
            var tasks = this._taskMapper.GetAllTasks(blueprints, eventResponse.Id, eventResponse.EventDate, organizerId);
            await this._taskCommand.InsertRangeEventTasks(tasks);
            return this._taskMapper.GetAllCreateResponses(tasks);
        }
    }
}
