using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces.IMappers;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public class BlueprintMapper : IBlueprintMapper
    {
        public async Task<List<CreateBlueprintResponse>> GetAllCreateResponses(IEnumerable<ServiceBlueprint> blueprints)
        {
            return blueprints.Select(b => new CreateBlueprintResponse
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                DaysBeforeEvent = b.DaysBeforeEvent,
                ServiceId = b.AssociatedServiceId,
            }).ToList();
        }

        public async Task<List<ServiceBlueprint>> GetAllServiceBlueprints(IEnumerable<ServiceBlueprintRequest> request)
        {
            return request.Select(r => new ServiceBlueprint
            {
                Name = r.Name,
                Description = r.Description,
                DaysBeforeEvent = r.DaysBeforeEvent,
                AssociatedServiceId = r.AssociatedServiceId,
            }).ToList();
        }
    }
}
