using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructrure.Persistence.EntityConfiguration
{
    public class TaskBlueprintConfiguration : IEntityTypeConfiguration<TaskBlueprint>
    {
        public void Configure(EntityTypeBuilder<TaskBlueprint> entity)
        {
            entity.ToTable("TaskBlueprint");
            entity.HasKey(tb => tb.Id);
            entity.Property(tb => tb.Id)
                  .HasColumnName("id")
                  .ValueGeneratedOnAdd();

            entity.UseTphMappingStrategy()
                  .HasDiscriminator<string>("blueprint_type")
                  .HasValue<EventBlueprint>("event_blueprint")
                  .HasValue<ServiceBlueprint>("service_blueprint");

            entity.HasMany(tb => tb.EventTasks)
                  .WithOne(et => et.Blueprint)
                  .HasForeignKey(et => et.BlueprintId);
        }
    }
}
