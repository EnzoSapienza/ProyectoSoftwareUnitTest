using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaskReference
    {
        [Required]
        [Column("id")]
        [Key]
        public int Id { get; set;  }

        [Required]
        [Column("entity_id")]
        public int EntityId { get; set; }

        [Required]
        [Column("entity_type", TypeName = "varchar(MAX)")]
        public required string EntityType { get; set; }
        
        [Required]
        [Column("task_id")]
        public int EventTaskId { get; set; }

        public required EventTask EventTask { get; set; }
    }
}
