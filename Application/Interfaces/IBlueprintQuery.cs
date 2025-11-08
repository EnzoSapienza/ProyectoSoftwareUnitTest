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
        Task<IList<ServiceBlueprint>> GetBlueprintsByServiceIds(IList<int> serviceIds, int eventId);

        Task<IList<EventBlueprint>> GetBlueprintsByEventTypeId(int eventTypeId, int eventId);
    }
}
