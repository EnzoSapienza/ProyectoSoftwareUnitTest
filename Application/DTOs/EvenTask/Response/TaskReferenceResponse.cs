namespace Application.DTOs.EvenTask.Response
{
    public class TaskReferenceResponse
    {
        public int Id { get; set; }
        public int EntityId { get; set; }
        public string EntityType { get; set; }
        public int EventTaskId { get; set; }
    }
}
