using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.Query
{
    public class BlueprintQuery : IBlueprintQuery
    {
        private readonly TaskDbContext _context;
        public BlueprintQuery(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<IList<EventBlueprint>> GetBlueprintsByEventTypeId(int eventTypeId, int eventId)
        {
            return await _context.TaskBlueprints
                .OfType<EventBlueprint>()
                .Where(tb => tb.AssociatedTypeId == eventTypeId && !tb.EventTasks.Any(et => et.EventId == eventId))
                .ToListAsync();
        }

        public async Task<IList<ServiceBlueprint>> GetBlueprintsByServiceIds(IList<int> serviceIds, int eventId)
        {
            return await _context.TaskBlueprints
                .OfType<ServiceBlueprint>()
                .Where(tb => serviceIds.Contains(tb.AssociatedServiceId) && !tb.EventTasks.Any(et => et.EventId == eventId))
                .ToListAsync();
        }
    }
}
