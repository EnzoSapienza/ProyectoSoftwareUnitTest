using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IBlueprintQuery
    {
        Task<IList<EventBlueprint>> GetEventBlueprints(int eventTypeId, int eventId = -1);

        Task<IList<ServiceBlueprint>> GetServiceBlueprints(int serviceId, int eventId = -1);

        Task<IList<ServiceBlueprint>> GetServiceBlueprints(IEnumerable<int> serviceIds, int eventId = -1);
    }
}
