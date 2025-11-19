using Application.DTOs;
using Application.DTOs.External;
using Application.Interfaces.IHttpApi;
using Infrastructure.HttpRequest;
using Microsoft.Extensions.Logging;

namespace Infrastructrure.HttpRequests
{
    public class EventRequest(ILogger<EventRequest> logger, IEventApi api) : AbstractRequest<EventRequest>(logger), IEventRequest
    {
        private readonly IEventApi _api = api;

        public async Task<EventResponse?> GetEvent(int id)
        {
            return await Fetch(async () =>
            {
                return await this._api.GetEvent(id, ["Contracts"]);
            });
        }

        public async Task<IdResponse?> GetEventType(int id)
        {
            return await Fetch(async () =>
            {
                return await this._api.GetEventType(id);
            });
        }
    }
}
