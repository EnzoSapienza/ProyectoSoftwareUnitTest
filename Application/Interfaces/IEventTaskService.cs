using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEventTaskService
    {
        Task<CreateEventTaskResponse> CreateEventTask(EventTaskRequest request);

        Task<EventTaskResponse> GetEventTaskById(int id);

        Task<EventTaskResponse> Update(int id, EventTaskUpdate dto);

      
        Task<List<EventTaskResponse>> GetAllTasks(
            int userId,
            string? status,
            bool orderByDateAsc);
        Task<List<EventTaskResponse>> GetTasksWithFilters(
            int userId,
            EventTaskFilterRequest filters);
    }
}