using System.Reflection.Metadata.Ecma335;

namespace TaskApp.Models
{
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }
    public class TodoTask
    {
        //TASK INFO..

        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Desc { get; private set; }
        public bool IsComplete { get; private set; }

        //PRIORITY LEVEL: LOW/HIGH/MEDIUM
        public PriorityLevel PriorityLevel { get; private set; }

        //DATES AND DEADLINES
        public DateTime DueDate { get; private set; }
        public DateTime CreateAt { get; private set; }
        public DateTime UpdateAt { get; private set; }

        public TodoTask
        (
            string title,
            string desc,  
            PriorityLevel priority,
            DateTime dueDate
        ) 
        {

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("Check the title and the description.");
            if (DueDate < DateTime.Now)
                throw new ArgumentException("The current date should not be greater than the deadline.");
             
                Id = Guid.NewGuid();
                Title = title;
                Desc = desc; 
                PriorityLevel = priority;
                DueDate = dueDate;
                CreateAt = DateTime.Now;
                UpdateAt = DateTime.Now;
                IsComplete = false;
        }
             
        public bool ChangeTaskTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Check the title..");

            Title = title;

            return true;

        }
        public bool ChangeTaskDesc(string desc)
        {
            if (string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("Check the Description..");

            Desc = desc;

            return true;

        }
        public bool ChangeTaskStatus(bool isComplete)
        {
            if (isComplete == IsComplete)
                return false;

            IsComplete = isComplete;

            return true;

        }

        public bool ChangeTaskPriority(PriorityLevel? pr)
        {
            if (pr == PriorityLevel)
                return false;
            if (pr == null)
                throw new ArgumentException("The provided argument is null.");
            PriorityLevel = (PriorityLevel)pr;

            return true;

        }

        public DateTime SetLastUpdate()
        {
            UpdateAt = DateTime.Now;

            return UpdateAt;
        }
        public void ChangeDueDate(DateTime? dueDate)
        {
            if (dueDate == null)
                throw new ArgumentException("The provided argument is null.");
            if (dueDate < DateTime.Now)
                throw new ArgumentException("The dueDate Should be greater than the current date.");


            DueDate = (DateTime)dueDate;
        }





    }

    
}
