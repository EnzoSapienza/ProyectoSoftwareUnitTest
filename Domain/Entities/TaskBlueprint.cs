using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaskBlueprint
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
        public string Description { get; set; }

        [Column("associated_service_id")]
        public int? AssociatedServiceId { get; set; }

        public IList<TaskCreationRule>? TaskCreationRules { get; set; }
        public IList<EventTask>? EventTasks { get; set; }
    }
}
