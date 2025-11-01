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

        public async Task<EventTaskResponse> GetEventTaskResponse(EventTask enitity)
        {
            return new EventTaskResponse
            {
                Id = enitity.Id,
                EventId = enitity.EventId,
                BlueprintId = enitity.BlueprintId,
                Name = enitity.Name,
                DueDate = enitity.DueDate,
                Status = enitity.Status,
                CreatedAt = enitity.CreatedAt,
                UpdatedAt = enitity.UpdatedAt,
                Result = enitity.Result
            };
        }
    }
}
