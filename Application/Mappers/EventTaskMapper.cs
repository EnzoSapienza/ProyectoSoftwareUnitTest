using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces.IMappers;
using Domain.Entities;
using Domain.Enums;

namespace Application.Mappers
{
    public class EventTaskMapper : IEventTaskMapper
    {
        public async Task<EventTask> GetEventTaskEntity(Guid organizerId, EventTaskRequest request)
        {
            return new EventTask
            {
                EventId = request.EventId,
                OrganizerId = organizerId,
                Name = request.Name,
                DueDate = request.DueDate,
                Status = StatusEnum.Pendiente,
                Result = string.Empty,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }

        public async Task<CreateEventTaskResponse> GetCreateEventTaskResponse(EventTask entity)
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

        public async Task<EventTaskResponse> GetEventTaskResponse(EventTask entity)
        {
            return await Task.FromResult(new EventTaskResponse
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
            });
        }


        public async Task<DetailedEventTaskResponse> GetDetailedEventTaskResponse(EventTask entity)
        {
            return await Task.FromResult(new DetailedEventTaskResponse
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
                Blueprint = entity.Blueprint != null ? new TaskBlueprintResponse
                {
                    Id = entity.Blueprint.Id,
                    Name = entity.Blueprint.Name,
                    Description = entity.Blueprint.Description,
                } : null,

                TaskReferences = entity.TaskReferences?.Select(tr => new TaskReferenceResponse
                {
                    Id = tr.Id,
                    EntityId = tr.EntityId,
                    EntityType = tr.EntityType,
                    EventTaskId = tr.EventTaskId
                }).ToList()
            });
        }

        public async Task<EventTask> UpdateEventTask(EventTask entity, EventTaskUpdate dto)
        {
            entity.Name = dto.Name ?? entity.Name;
            entity.DueDate = dto.DueDate ?? entity.DueDate;
            entity.Status = dto.Status ?? entity.Status;
            entity.Result = dto.Result ?? entity.Result;
            entity.UpdatedAt = DateTime.UtcNow;

            return entity;
        }

        public async Task<List<EventTask>> GetFromBlueprints(IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate, Guid organizerId)
        {
            return blueprints.Select(blueprint => new EventTask
            {
                OrganizerId = organizerId,
                EventId = eventId,
                BlueprintId = blueprint.Id,
                Name = blueprint.Name,
                Description = blueprint.Description,
                DueDate = eventDate.AddDays(-blueprint.DaysBeforeEvent),
                Status = StatusEnum.Pendiente,
                Result = string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }).ToList();
        }

        public async Task<List<CreateEventTaskResponse>> GetAllCreateResponses(IList<EventTask> entities)
        {
            var responses = entities.Select(async e => await this.GetCreateEventTaskResponse(e)).ToList();
            return [.. await Task.WhenAll(responses)];
        }
    }
}
