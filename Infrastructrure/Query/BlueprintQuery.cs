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

        public async Task<IList<EventBlueprint>> GetBlueprintsByEventTypeId(int eventTypeId)
        {
            var temp = await _context.TaskBlueprints
                .OfType<EventBlueprint>()
                .AsNoTracking()
                .ToListAsync();

            return await _context.TaskBlueprints
                .OfType<EventBlueprint>()
                .Where(tb => tb.AssociatedTypeId == eventTypeId)
                .ToListAsync();
        }

        public async Task<IList<ServiceBlueprint>> GetBlueprintsByServiceIds(IList<int> serviceIds)
        {
            return await _context.TaskBlueprints
                .OfType<ServiceBlueprint>()
                .Where(tb => serviceIds.Contains(tb.AssociatedServiceId))
                .ToListAsync();
        }
    }
}
