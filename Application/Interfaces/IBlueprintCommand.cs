using Domain.Entities;

namespace Application.Interfaces
{
    public interface IBlueprintCommand
    {
        Task AddRangeAsync(IEnumerable<TaskBlueprint> Blueprints);
        Task SaveChanges();
    }
}
