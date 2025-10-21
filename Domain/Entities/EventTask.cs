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
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("event_id")]
        public int EventId { get; set; }

        [Required]
        [Column("name", TypeName = "varchar(MAX)")]
        public required string Name { get; set; }

        [Required]
        [Column("due_date")]
        public DateOnly DueDate { get; set; }

        [Required]
        [Column("status", TypeName = "varchar(MAX)")]
        public required string Status { get; set; }

        [Required(AllowEmptyStrings = true)]
        [Column("result", TypeName = "varchar(MAX)")]
        public required string Result { get; set; }

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }


        [Required]
        [Column("blueprint_id")]
        public int BlueprintId { get; set; }

        public TaskBlueprint? Blueprint { get; set; }

        public IList<TaskReference>? TaskReferences { get; set; }
    }
}
