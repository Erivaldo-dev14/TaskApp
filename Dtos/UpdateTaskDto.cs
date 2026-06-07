using TaskApp.Models;

namespace TaskApp.Dtos
{
    public class UpdateTaskDto
    {
        public string? Title { get;  set; }
        public string? Desc { get;  set; }
        public bool? IsComplete { get;  set; }
        public PriorityLevel? PriorityLevel { get;  set; }
        public DateTime? DueDate { get;  set; }
    }
}
