using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructrure.Persistence.EntityConfiguration
{
    public class TaskBlueprintConfiguration : IEntityTypeConfiguration<TaskBlueprint>
    {
        public void Configure(EntityTypeBuilder<TaskBlueprint> entity)
        {
            entity.ToTable("TaskBlueprint");
            entity.HasKey("Id");
            entity.Property(tb => tb.Id).ValueGeneratedOnAdd();

            entity.HasMany(tb => tb.EventTasks)
                .WithOne(et => et.Blueprint)
                .HasForeignKey(et => et.BlueprintId);

            entity.HasMany(tb => tb.TaskCreationRules)
                .WithOne(tcr => tcr.TaskBlueprint)
                .HasForeignKey(tcr => tcr.TaskBlueprintId);
        }
    }
}
