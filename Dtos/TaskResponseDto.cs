using TaskApp.Models;

namespace TaskApp.Dtos
{
    public class TaskResponseDto
    {
        public Guid Id { get;  set; }
        public string? Title { get;  set; }
        public string? Desc { get;  set; }
        public bool IsComplete { get; set; }

        //PRIORITY LEVEL: LOW/HIGH/MEDIUM
        public PriorityLevel PriorityLevel { get;  set; }

        //DATES AND DEADLINES
        public DateTime DueDate { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get;  set; }
    }
}
