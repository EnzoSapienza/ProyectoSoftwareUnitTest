using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaskCreationRule
    {
        [Required]
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("trigger_type", TypeName = "varchar(MAX)")]
        public required string TriggerType { get; set; }

        [Required]
        [Column("trigger_value", TypeName = "varchar(MAX)")]
        public required string TriggerValue { get; set; }

        [Required]
        [Column("days_before_event")]
        public int DaysBeforeEvent { get; set; }

        [Column("task_name_template", TypeName = "varchar(MAX)")]
        public string? TaskNameTemplate { get; set; }

        [Required]
        [Column("task_blueprint_id")]
        public int TaskBlueprintId { get; set; }

        public TaskBlueprint? TaskBlueprint { get; set; }
    }
}
