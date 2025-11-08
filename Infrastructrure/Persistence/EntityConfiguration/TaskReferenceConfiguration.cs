using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructrure.Persistence.EntityConfiguration
{
    public class TaskReferenceConfiguration : IEntityTypeConfiguration<TaskReference>
    {
        public void Configure(EntityTypeBuilder<TaskReference> entity)
        {
            entity.ToTable("Task_Reference");
            entity.HasKey(tb => tb.Id);
            entity.Property(tb => tb.Id)
                  .HasColumnName("id")
                  .ValueGeneratedOnAdd();

            entity.HasOne(tr => tr.EventTask)
                  .WithMany(et => et.TaskReferences)
                  .HasForeignKey(tr => tr.EventTaskId)
                  .IsRequired();
        }
    }
}
