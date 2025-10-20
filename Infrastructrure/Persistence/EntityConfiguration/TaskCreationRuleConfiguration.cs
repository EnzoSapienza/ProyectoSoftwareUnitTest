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
    public class TaskCreationRuleConfiguration : IEntityTypeConfiguration<TaskCreationRule>
    {
        public void Configure(EntityTypeBuilder<TaskCreationRule> entity)
        {
            entity.ToTable("TaskCreationRule");
            entity.HasKey("Id");
            entity.Property(tc => tc.Id).ValueGeneratedOnAdd();

            entity.HasOne(tc => tc.TaskBlueprint)
                .WithMany(tb => tb.TaskCreationRules)
                .HasForeignKey(tc => tc.TaskBlueprintId);
        }
    }
}
