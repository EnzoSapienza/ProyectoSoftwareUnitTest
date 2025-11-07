using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces.IMappers;
using Domain.Entities;
using Domain.Enums;

namespace Application.Mappers
{
    public class EventTaskMapper : IEventTaskMapper
    {
        public async Task<EventTask> GetEventTaskEntity(EventTaskRequest request)
        {
            return new EventTask
            {
                EventId = request.EventId,
                OrganizerId = 0,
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
            return new EventTaskResponse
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
                UpdatedAt = entity.UpdatedAt
            };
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

        public async Task<EventTask> GetFromBlueprint(TaskBlueprint blueprint, int eventId, DateTime eventDate)
        {
            return new EventTask
            {
                OrganizerId = 0,
                EventId = eventId,
                Name = blueprint.Name,
                Description = blueprint.Description,
                DueDate = eventDate.AddDays(-blueprint.DaysBeforeEvent),
                Status = StatusEnum.Pendiente,
                Result = string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
