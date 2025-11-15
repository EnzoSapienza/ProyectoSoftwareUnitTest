using Application.DTOs.External;
using Application.DTOs.Response;
using Application.Interfaces.IHttpApi;
using Infrastructure.HttpRequest;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.HttpRequests
{
    public class EventRequest : AbstractRequest<EventRequest>, IEventRequest
    {
        private readonly IEventApi _api;

        public EventRequest(ILogger<EventRequest> logger, IEventApi api) : base(logger) => this._api = api;

        public async Task<EventResponse?> GetEvent(int id)
        {
            return await Fetch(async () =>
            {
                return await this._api.GetEvent(id);
            });
        }

        public async Task<EventTypeResponse?> GetEventType(int id)
        {
            return await Fetch(async () =>
            {
                return await this._api.GetEventType(id);
            });
        }
    }
}
