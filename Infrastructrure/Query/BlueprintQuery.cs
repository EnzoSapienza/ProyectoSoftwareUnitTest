using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Infrastructrure.Query
{
    public class BlueprintQuery(TaskDbContext context) : IBlueprintQuery
    {
        private readonly TaskDbContext _context = context;

        public async Task<TaskBlueprint?> GetBlueprint(int id)
        {
            return await this._context.TaskBlueprints.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IList<EventBlueprint>> GetEventBlueprints(int eventTypeId, int eventId = -1)
        {
            return await GetBlueprints<EventBlueprint>(eventId)
                .Where(sb => sb.AssociatedTypeId == eventTypeId)
                .ToListAsync();
        }

        public async Task<IList<ServiceBlueprint>> GetServiceBlueprints(int serviceId, int eventId = -1)
        {
            return await GetBlueprints<ServiceBlueprint>(eventId)
                .Where(sb => sb.AssociatedServiceId == serviceId)
                .ToListAsync();
        }

        public async Task<IList<ServiceBlueprint>> GetServiceBlueprints(IEnumerable<int> serviceIds, int eventId = -1)
        {
            return await GetBlueprints<ServiceBlueprint>(eventId)
                .Where(sb => serviceIds.Contains(sb.AssociatedServiceId))
                .ToListAsync();
        }

        private IQueryable<T> GetBlueprints<T>(int eventId)
            where T : TaskBlueprint
        {
            return _context.TaskBlueprints
                .OfType<T>()
                .AsNoTracking()
                .Where(tb => !tb.EventTasks.Any(et => et.EventId == eventId));
        }

    }
}
