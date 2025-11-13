using Application.Interfaces;
using Domain.Entities;
using Infrastructrure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.Command
{
    public class BlueprintCommand (TaskDbContext context) : IBlueprintCommand
    {
        private readonly TaskDbContext _context = context;
        public async Task AddRangeAsync(IEnumerable<TaskBlueprint> Blueprints)
        {
            await this._context.TaskBlueprints
                .AddRangeAsync(Blueprints);
            await this._context.SaveChangesAsync();
        }
    }
}
