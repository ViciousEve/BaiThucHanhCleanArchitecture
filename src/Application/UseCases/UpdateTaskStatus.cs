using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Ports;

namespace Application.UseCases
{
    public class UpdateTaskStatus
    {
        private readonly ITaskRepository _taskRepository;
        public UpdateTaskStatus(ITaskRepository taskRepository) 
        {
            _taskRepository = taskRepository;
        }

        public void Execute(Domain.ValueObjects.TaskId taskId,string newStatus)
        {
            var newTaskStatus = Enum.Parse<Domain.ValueObjects.TaskStatus>(newStatus);
            var task = _taskRepository.FindById(taskId);
            if (task == null)
            {
                throw new ArgumentException("Task not found.");
            }
            task.ChangeStatus(newTaskStatus);

            _taskRepository.Save(task);
        }
    }
}
