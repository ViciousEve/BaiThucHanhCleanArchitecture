using System;
using Domain.ValueObjects;
using Task = Domain.Entities.Task;
using TaskStatus = Domain.ValueObjects.TaskStatus;

namespace Application.Ports
{
    public interface ITaskRepository
    {
        void Save(Task task);
        Task? FindById(TaskId id);
        List<Task> FindByStatus(TaskStatus status);
        void Delete(TaskId id);
    }
}
