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
    public class EventTaskConfiguration : IEntityTypeConfiguration<EventTask>
    {
        public void Configure(EntityTypeBuilder<EventTask> entity)
        {
            entity.ToTable("EventTask");
            entity.HasKey("Id");
            entity.Property(et => et.Id).ValueGeneratedOnAdd();

            entity.HasOne(et => et.Blueprint)
                .WithMany(tb => tb.EventTasks)
                .HasForeignKey(et => et.BlueprintId);

            entity.HasMany(et => et.TaskReferences)
                .WithOne(tr => tr.EventTask)
                .HasForeignKey(tr => tr.EventTaskId);
        }
    }
}
