namespace Application.DTOs.External
{
    public class EventResponse
    {
        public int Id { get; set; }
        public required DateTime EventDate { get; set; }
        public required Guid OrganizerId { get; set; }
        
        public required IdResponse EventType { get; set; }

        public required IEnumerable<ContractResponse> Contracts { get; set; }
    }
}
