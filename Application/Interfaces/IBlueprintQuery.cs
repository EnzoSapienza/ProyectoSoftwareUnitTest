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
        Task<IList<TaskBlueprint>> GetBlueprintsByServiceIds(IList<int> serviceIds);

        Task<IList<TaskBlueprint>> GetBlueprintsByEventTypeId(int eventTypeId);
    }
}
