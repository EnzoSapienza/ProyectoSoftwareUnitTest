using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;

namespace Infrastructrure.Command
{
    public class BlueprintCommand(TaskDbContext context) : IBlueprintCommand
    {
        private readonly TaskDbContext _context = context;
        public async Task AddRangeAsync(IEnumerable<TaskBlueprint> Blueprints)
        {
            await this._context.TaskBlueprints
                .AddRangeAsync(Blueprints);
            await this._context.SaveChangesAsync();
        }

        public async Task SaveChanges()
        {
            await this._context.SaveChangesAsync();
        }
    }
}
