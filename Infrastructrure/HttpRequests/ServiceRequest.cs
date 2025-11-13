using Application.Interfaces.IHttpApi;
using Infrastructure.HttpRequest;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.HttpRequests
{
    public class ServiceRequest: AbstractRequest<ServiceRequest>, IServiceRequest
    {
        private readonly IServiceApi _api;

        public ServiceRequest(ILogger<ServiceRequest> logger, IServiceApi api) : base(logger) => this._api = api;
    }
}
