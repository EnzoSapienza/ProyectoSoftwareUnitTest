using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class ServiceBlueprint : TaskBlueprint
    {
        [Column("associated_service_id")]
        public required int AssociatedServiceId { get; set; }
    }
}
