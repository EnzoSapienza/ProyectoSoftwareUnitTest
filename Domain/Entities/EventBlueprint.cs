using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class EventBlueprint : TaskBlueprint
    {
        [Column("associated_type_id")]
        public required int AssociatedTypeId { get; set; }
    }
}
