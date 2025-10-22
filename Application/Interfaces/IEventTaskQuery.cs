using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Response;

namespace Application.Interfaces
{
    public interface IEventTaskQuery
    {
        Task<EventTaskResponse?> GetById(int id);
    }
}
