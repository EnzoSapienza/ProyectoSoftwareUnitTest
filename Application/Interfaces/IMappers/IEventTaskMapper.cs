using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IMappers
{
    public interface IEventTaskMapper
    {
        Task<EventTask> GetEventTaskEntity(EventTaskRequest request);
        Task<CreateEventTaskResponse> GetCreateEventTaskResponse(EventTask enitity);
        Task<EventTaskResponse> GetEventTaskResponse(EventTask enitity);
        Task<DetailedEventTaskResponse> GetDetailedEventTaskResponse(EventTask entity);
    }
}
