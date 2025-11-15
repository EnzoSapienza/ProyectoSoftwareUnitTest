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
        Task<IList<ServiceBlueprint>> GetBlueprints(IEnumerable<int> serviceIds, int eventId);

        Task<IList<ServiceBlueprint>> GetBlueprints(IEnumerable<int> serviceIds);

        Task<IList<EventBlueprint>> GetBlueprints(int eventTypeId, int eventId);

        Task<IList<EventBlueprint>> GetBlueprints(int eventTypeId);
    }
}
