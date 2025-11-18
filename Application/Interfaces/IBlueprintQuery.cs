using Domain.Entities;

namespace Application.Interfaces
{
    public interface IBlueprintQuery
    {
        Task<TaskBlueprint?> GetBlueprint(int id);
        Task<IList<EventBlueprint>> GetEventBlueprints(int eventTypeId, int eventId = -1);

        Task<IList<ServiceBlueprint>> GetServiceBlueprints(int serviceId, int eventId = -1);

        Task<IList<ServiceBlueprint>> GetServiceBlueprints(IEnumerable<int> serviceIds, int eventId = -1);
    }
}
