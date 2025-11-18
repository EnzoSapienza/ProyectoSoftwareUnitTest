using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Entities
{
    public abstract class TaskBlueprint
    {
        [Required]
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("name", TypeName = "varchar(MAX)")]
        public required string Name { get; set; }

        [Required(AllowEmptyStrings = true)]
        [Column("description", TypeName = "varchar(MAX)")]
        public string? Description { get; set; }

        [Required]
        [Column("days_before_event")]
        public int DaysBeforeEvent { get; set; }

        public ICollection<EventTask>? EventTasks { get; set; }
    }
}