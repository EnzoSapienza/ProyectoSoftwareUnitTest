namespace Application.DTOs.Response.EventTask
{
    public class DetailedEventTaskResponse : EventTaskResponse
    {
        public TaskBlueprintResponse? Blueprint { get; set; }
    }
}
