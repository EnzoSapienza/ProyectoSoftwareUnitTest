using Application.DTOs.Request.Blueprint;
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
            this._context.TaskBlueprints.AddRange(Blueprints.ToList());
            await this._context.SaveChangesAsync();
        }

        public async Task SaveChanges()
        {
            await this._context.SaveChangesAsync();
        }
    }
}