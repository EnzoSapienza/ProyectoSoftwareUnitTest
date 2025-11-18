namespace Application.DTOs.EvenTask.Response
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
