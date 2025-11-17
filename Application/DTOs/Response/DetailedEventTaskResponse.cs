namespace Application.DTOs.Response
{
    public class DetailedEventTaskResponse : EventTaskResponse
    {
        public TaskBlueprintResponse? Blueprint { get; set; }
        public IList<TaskReferenceResponse>? TaskReferences { get; set; }
    }
}
