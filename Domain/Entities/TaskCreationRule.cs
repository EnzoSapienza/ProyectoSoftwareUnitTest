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
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        [Column("Trigger_Type", TypeName = "varchar(MAX)")]
        public required string TriggerType { get; set; }

        [Required]
        [Column("Trigger_Value", TypeName = "varchar(MAX)")]
        public required string TriggerValue { get; set; }

        [Required]
        [Column("Days_Before_Event")]
        public int DaysBeforeEvent { get; set; }

        [Column("Task_Name_Template", TypeName = "varchar(MAX)")]
        public string? TaskNameTemplate { get; set; }

        [Required]
        [Column("Task_Blueprint_Id")]
        public int TaskBlueprintId { get; set; }

        public TaskBlueprint? TaskBlueprint { get; set; }
    }
}
