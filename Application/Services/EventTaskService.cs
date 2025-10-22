using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;

namespace Application.Services
{
    public class EventTaskService : IEventTaskService
    {
        private readonly IEventTaskCommand _command;
        private readonly IEventTaskQuery _query;

        public EventTaskService(IEventTaskCommand command, IEventTaskQuery query)
        {
            _command = command;
            _query = query;
        }

        public async Task<EventTaskResponse> Update(int id, EventTaskUpdate dto)
        {
            // Primero verificar si existe
            var existing = await _query.GetById(id);
            if (existing == null)
                throw new KeyNotFoundException($"EventTask with id {id} not found.");

            // Actualizar usando el Command
            var updated = await _command.Update(id, dto);
            return updated;
        }
    }
}
