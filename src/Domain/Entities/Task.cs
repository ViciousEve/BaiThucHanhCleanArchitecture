using System;
using Domain.ValueObjects;
using TaskStatus = Domain.ValueObjects.TaskStatus;

namespace Domain.Entities
{
    public class Task
    {
        public TaskId Id { get; }
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public TaskStatus Status { get; private set; }
        public DateTime CreatedAt { get; }
        
        public Task(TaskId id, string title, string? description = null)
        {
            if(string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.");
            }

            Id = id;
            Title = title;
            Description = description;
            Status = TaskStatus.TODO;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateTitle(string newTitle)
        {
            if(string.IsNullOrWhiteSpace(newTitle))
            {
                throw new ArgumentException("Title cannot be empty.");
            }
            Title = newTitle;
        }

        public void ChangeStatus(TaskStatus newStatus)
        {
            if(!Enum.IsDefined(typeof(TaskStatus), newStatus))
            {
                throw new ArgumentException("Invalid task status.");
            }

            if(Status == TaskStatus.DONE && newStatus != TaskStatus.DONE)
            {
                throw new InvalidOperationException("Cannot change status from DONE to another status.");
            }

            Status = newStatus;
        }
    }
}
