using Application.DTOs.Response;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHttpApi
{
    public interface IEventApi
    {
        [Get("/Event/{id}")]
        Task<ApiResponse<EventResponse>> GetEvent(int id);

        [Get("/EventType/{id}")]
        Task<ApiResponse<EventTypeResponse>> GetEventType(int id);
    }
}
