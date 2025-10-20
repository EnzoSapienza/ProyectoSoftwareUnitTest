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
    public class TaskReferenceConfiguration : IEntityTypeConfiguration<TaskReference>
    {
        public void Configure(EntityTypeBuilder<TaskReference> entity)
        {
            entity.ToTable("Task_Reference");
            entity.HasKey("Id");
            entity.Property(tr => tr.Id).ValueGeneratedOnAdd();

            entity.HasOne(tr => tr.EventTask)
                .WithMany(et => et.TaskReferences)
                .HasForeignKey(tr => tr.EventTaskId);
        }
    }
}
