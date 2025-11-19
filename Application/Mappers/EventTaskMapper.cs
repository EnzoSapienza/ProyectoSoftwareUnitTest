using Application.DTOs.Request.EventTask;
using Application.DTOs.Response.EventTask;
using Application.Interfaces.IMappers;
using Domain.Entities;
using Domain.Enums;

namespace Application.Mappers
{
    public class EventTaskMapper(IBlueprintMapper blueprintMapper) : IEventTaskMapper
    {
        private readonly IBlueprintMapper _blueprintMapper = blueprintMapper;

        public EventTask GetEventTask(Guid organizerId, EventTaskRequest request)
        {
            return new EventTask
            {
                EventId = request.EventId,
                OrganizerId = organizerId,
                Name = request.Name,
                Description = request.Description,
                DueDate = request.DueDate,
                Status = StatusEnum.Pendiente,
                Result = string.Empty,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }

        public CreateEventTaskResponse GetCreateEventTaskResponse(EventTask entity)
        {
            return new CreateEventTaskResponse
            {
                Id = entity.Id,
                EventId = entity.EventId,
                Name = entity.Name,
                Description = entity.Description,
                DueDate = entity.DueDate
            };
        }

        public EventTaskResponse GetEventTaskResponse(EventTask entity)
        {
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


        public DetailedEventTaskResponse GetDetailedEventTaskResponse(EventTask entity)
        {
            return new DetailedEventTaskResponse
            {
                Id = entity.Id,
                EventId = entity.EventId,
                BlueprintId = entity.BlueprintId,
                Name = entity.Name,
                Description = entity.Description,
                DueDate = entity.DueDate,
                Status = entity.Status,
                Result = entity.Result,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,

                // Incluir Blueprint y TaskReferences
                Blueprint = entity.Blueprint == null ? null :
                    this._blueprintMapper.GetTaskBlueprintResponse(entity.Blueprint),

                TaskReferences = entity.TaskReferences?.Select(tr => new TaskReferenceResponse
                {
                    Id = tr.Id,
                    EntityId = tr.EntityId,
                    EntityType = tr.EntityType,
                    EventTaskId = tr.EventTaskId
                })
            };
        }

        public EventTask UpdateEventTask(EventTask entity, EventTaskUpdate dto)
        {
            entity.Name = dto.Name ?? entity.Name;
            entity.Description = dto.Description ?? entity.Description;
            entity.DueDate = dto.DueDate ?? entity.DueDate;
            entity.Status = dto.Status ?? entity.Status;
            entity.Result = dto.Result ?? entity.Result;
            entity.UpdatedAt = DateTime.UtcNow;

            return entity;
        }

        public IEnumerable<EventTask> GetAllTasks(IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate, Guid organizerId)
        {
            var result = new List<EventTask>();

            // Precalcular límites en días para evitar ArgumentOutOfRangeException al llamar a AddDays
            double minAllowed = (DateTime.MinValue - eventDate).TotalDays;
            double maxAllowed = (DateTime.MaxValue - eventDate).TotalDays;

            foreach (var blueprint in blueprints)
            {
                // Queremos restar blueprint.DaysBeforeEvent días -> delta negativo
                double delta = -blueprint.DaysBeforeEvent;

                // Clamp para que no salga del rango válido de DateTime
                double clampedDelta = Math.Min(Math.Max(delta, minAllowed), maxAllowed);
                DateTime dueDate = eventDate.AddDays(clampedDelta);

                result.Add(new EventTask
                {
                    OrganizerId = organizerId,
                    EventId = eventId,
                    BlueprintId = blueprint.Id,
                    Name = blueprint.Name,
                    Description = blueprint.Description,
                    DueDate = dueDate,
                    Status = StatusEnum.Pendiente,
                    Result = string.Empty,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            return result;
        }

        public IEnumerable<CreateEventTaskResponse> GetAllCreateResponses(IEnumerable<EventTask> entities)
        {
            return entities.Select(GetCreateEventTaskResponse);
        }

        public IEnumerable<EventTaskResponse> GetAllResponses(IEnumerable<EventTask> tasks)
        {
            return tasks.Select(GetEventTaskResponse);
            throw new NotImplementedException();
        }
    }
}
