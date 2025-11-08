using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructrure.Persistence.EntityConfiguration
{
    public class EventTaskConfiguration : IEntityTypeConfiguration<EventTask>
    {
        public void Configure(EntityTypeBuilder<EventTask> entity)
        {
            entity.ToTable("EventTask");
            entity.HasKey(tb => tb.Id);
            entity.Property(tb => tb.Id)
                  .HasColumnName("id")
                  .ValueGeneratedOnAdd();

            entity.HasIndex(et => new { et.EventId, et.BlueprintId })
                  .IsUnique();

            entity.Property(et => et.Status)
                  .HasConversion<string>()
                  .HasMaxLength(50)
                  .HasColumnName("status");

            entity.HasOne(et => et.Blueprint)
                  .WithMany(tb => tb.EventTasks)
                  .HasForeignKey(et => et.BlueprintId);

            entity.HasMany(et => et.TaskReferences)
                  .WithOne(tr => tr.EventTask)
                  .HasForeignKey(tr => tr.EventTaskId)
                  .IsRequired();
        }
    }
}
