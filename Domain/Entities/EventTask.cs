using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class EventTask
    {
        [Required]
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("Event_Id")]
        public int EventId { get; set; }

        [Required]
        [Column(TypeName = "varchar(MAX)")]
        public required string Name { get; set; }

        [Required]
        [Column("Due_Date")]
        public DateOnly DueDate { get; set; }

        [Required]
        [Column(TypeName = "varchar(MAX)")]
        public required string Status { get; set; }

        [Required(AllowEmptyStrings = true)]
        [Column(TypeName = "varchar(MAX)")]
        public required string Result { get; set; }

        [Required]
        [Column("Created_At")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column("Updated_At")]
        public DateTime UpdatedAt { get; set; }


        [Required]
        [Column("Blueprint_Id")]
        public int BlueprintId { get; set; }

        public TaskBlueprint? Blueprint { get; set; }

        public IList<TaskReference>? TaskReferences { get; set; }
    }
}
