using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Response;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IEventTaskQuery
    {
        Task<EventTaskResponse?> GetById(int id);

        EventTask? GetEventTaskById(int id);

        
        Task<List<EventTask>> GetAllTasksByUserId(
            int userId,
            string? status,
            bool orderByDateAsc);
    }
}