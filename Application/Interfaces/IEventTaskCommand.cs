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
    public interface IEventTaskCommand
    {
        Task InsertEventTask(EventTask eventTask);
        Task<EventTaskResponse> Update(int id, EventTaskUpdate dto);
    }
}
