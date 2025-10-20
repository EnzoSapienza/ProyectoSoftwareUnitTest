using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.Persistence
{
    public class TaskDbContext : DbContext
    {
        public DbSet<EventTask> EventTasks { get; set; }
        public DbSet<TaskBlueprint> TaskBlueprints { get; set; }
        public DbSet<TaskReference> TaskReferences { get; set; }
        public DbSet<TaskCreationRule> TaskCreationRules { get; set; }

        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskDbContext).Assembly);
        }
    }
}
