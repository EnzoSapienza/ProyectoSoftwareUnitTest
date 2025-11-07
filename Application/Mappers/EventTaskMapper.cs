using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces.IMappers;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public class EventTaskMapper : IEventTaskMapper
    {
        public async Task<EventTask> GetEventTaskEntity(EventTaskRequest request)
        {
            return new EventTask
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
        }

        public async Task<CreateEventTaskResponse> GetCreateEventTaskResponse(EventTask entity)
        {
            return new CreateEventTaskResponse
            {
                Id = entity.Id,
                EventId = entity.EventId,
                BlueprintId = entity.BlueprintId,
                Name = entity.Name,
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
                    AssociatedServiceId = entity.Blueprint.AssociatedServiceId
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
    }
}
