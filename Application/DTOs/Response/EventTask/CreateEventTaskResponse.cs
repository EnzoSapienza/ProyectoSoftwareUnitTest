namespace Application.DTOs.Response.EventTask
{
    public class CreateEventTaskResponse
    {
        public int Id { get; set; }
               
        public int EventId { get; set; }
               
        public string Name { get; set; }
               
        public string? Description { get; set; }
               
        public DateTime DueDate { get; set; }

    }
}
