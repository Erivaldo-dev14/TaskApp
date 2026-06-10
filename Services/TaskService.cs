using TaskApp.Dtos;
using TaskApp.Models;


namespace TaskApp.Services
{

    public static class TaskService
    {

        private static List<TodoTask> Tasks = new List<TodoTask>();
        


        public static TaskResponseDto AddTask(CreateTaskDto t)
        {
            if (t == null)
                throw new ArgumentException("The provided object is null...");



            TodoTask T = new TodoTask(t.Title, t.Desc, t.PriorityLevel, t.DueDate);

            Tasks.Add(T);

            return new TaskResponseDto
            {
                Id = T.Id,
                Title = T.Title,
                Desc = T.Desc,
                CreateAt = T.CreateAt,
                UpdateAt = T.UpdateAt,
                PriorityLevel = T.PriorityLevel,
                DueDate = T.DueDate,
                IsComplete = T.IsComplete
            };

        }

        public static bool RemoveTask(Guid id)
        {
            var d = Tasks.FirstOrDefault(ts => ts.Id == id);
            if(d == null)
                return false;

            Tasks.Remove(d);

            return true;
        }

        public static TaskResponseDto GetTask(Guid id)
        {
            var T = Tasks.FirstOrDefault(ts => ts.Id == id);
            if (T == null)
                throw new ArgumentException("The provided id is invalid...");


            return new TaskResponseDto
            {
                Id = T.Id,
                Title = T.Title,
                Desc = T.Desc,
                CreateAt = T.CreateAt,
                UpdateAt = T.UpdateAt,
                PriorityLevel = T.PriorityLevel,
                DueDate = T.DueDate,
                IsComplete = T.IsComplete
            };
        }

        public static TaskResponseDto UpdateTask(UpdateTaskDto update,Guid id)
        {
            var T = Tasks.FirstOrDefault(t => t.Id == id);

            if (T == null)
                throw new ArgumentException("We couldn't find the specified task.");

            if (update.Title != null)
                T.ChangeTaskTitle(update.Title);  
            if (update.Desc != null)
                T.ChangeTaskDesc(update.Desc);   
            if (update.PriorityLevel != null)
                T.ChangeTaskPriority(update.PriorityLevel.Value); 
            if (update.IsComplete != null)
                T.ChangeTaskStatus(update.IsComplete.Value);  
            if (update.DueDate != null)
                T.ChangeDueDate(update.DueDate.Value);
            T.SetLastUpdate();
            return new TaskResponseDto
            {
                Id = T.Id,
                Title = T.Title,
                Desc = T.Desc,
                CreateAt = T.CreateAt,
                UpdateAt = T.UpdateAt,
                PriorityLevel = T.PriorityLevel,
                DueDate = T.DueDate,
                IsComplete = T.IsComplete
            };
        }
        public static List<TaskResponseDto> TitleFilter(string title)
        {
            if (Tasks == null)
                return new List<TaskResponseDto>();

            return
                Tasks.Where(l => l.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).Select(T => new TaskResponseDto
                {
                    Id = T.Id,
                    Title = T.Title,
                    Desc = T.Desc,
                    CreateAt = T.CreateAt,
                    UpdateAt = T.UpdateAt,
                    PriorityLevel = T.PriorityLevel,
                    DueDate = T.DueDate,
                    IsComplete = T.IsComplete
                }).ToList();
        }
        public static List<TaskResponseDto> GetAllTasks()
        {
            if (Tasks == null)
                return new List<TaskResponseDto>();

            return
                Tasks.Select(T => new TaskResponseDto
                {
                    Id = T.Id,
                    Title = T.Title,
                    Desc = T.Desc,
                    CreateAt = T.CreateAt,
                    UpdateAt = T.UpdateAt,
                    PriorityLevel = T.PriorityLevel,
                    DueDate = T.DueDate,
                    IsComplete = T.IsComplete
                }).ToList();
        }
    }
}
