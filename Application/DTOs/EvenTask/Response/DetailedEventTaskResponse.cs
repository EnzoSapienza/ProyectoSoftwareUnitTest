using Application.DTOs.Blueprint.Response;

namespace Application.DTOs.EvenTask.Response
{
    public class DetailedEventTaskResponse : EventTaskResponse
    {
        public TaskBlueprintResponse? Blueprint { get; set; }
        public IEnumerable<TaskReferenceResponse>? TaskReferences { get; set; }
    }
}
