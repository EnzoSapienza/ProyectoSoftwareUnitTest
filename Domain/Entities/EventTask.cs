using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Entities
{
    public class EventTask
    {
        // Main Ids
        [Required]
        [Column("id")]
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("organizer_id")]
        public required Guid OrganizerId { get; set; }

        [Required]
        [Column("event_id")]
        public required int EventId { get; set; }

        [Column("google_task_id", TypeName = "varchar(MAX)")]
        public string? GoogleTaskId { get; set; }

        // Properties

        [Required]
        [Column("name", TypeName = "varchar(MAX)")]
        public required string Name { get; set; }

        [Required(AllowEmptyStrings = true)]
        [Column("description", TypeName = "varchar(MAX)")]
        public string? Description { get; set; }

        [Required]
        [Column("due_date")]
        public required DateTime DueDate { get; set; }

        [Required]
        [Column("status", TypeName = "varchar(MAX)")]
        public required StatusEnum Status { get; set; }

        [Required(AllowEmptyStrings = true)]
        [Column("result", TypeName = "varchar(MAX)")]
        public required string Result { get; set; }

        // Audit Fields

        [Required]
        [Column("created_at")]
        public required DateTime CreatedAt { get; set; }

        [Required]
        [Column("updated_at")]
        public required DateTime UpdatedAt { get; set; }

        // Foreign Keys

        [Column("reference_entity_type", TypeName = "varchar(100)")]
        public string? ReferenceEntityType { get; set; }

        [Column("reference_entity_id", TypeName = "varchar(100)")]
        public string? ReferenceEntityId { get; set; }

        [Column("blueprint_id")]
        public int? BlueprintId { get; set; }

        public TaskBlueprint? Blueprint { get; set; }

        public ICollection<TaskReference>? TaskReferences { get; set; }
    }
}
