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
        [Key]
        [Required]
        public int Id { get; set;  }

        [Required]
        [Column("Entity_Id")]
        public int EntityId { get; set; }

        [Required]
        [Column("Entity_Type", TypeName = "varchar(MAX)")]
        public required string EntityType { get; set; }
        
        [Required]
        [Column("Task_Id")]
        public int EventTaskId { get; set; }

        [Required]
        public EventTask? EventTask { get; set; }
    }
}
