namespace Application.DTOs.External
{
    public class EventResponse
    {
        public int Id { get; set; }
        public required DateTime EventDate { get; set; }
        public required Guid OrganizerId { get; set; }
        public required string Status { get; set; }
        
        public required EventTypeResponse EventType { get; set; }

        public required List<ServiceResponse> Services { get; set; }
    }
    
}
