using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Ports;

namespace Application.UseCases
{
    public class DeleteTask
    {
        private readonly ITaskRepository _taskRepository;
        public DeleteTask(ITaskRepository taskRepository) 
        {
            _taskRepository = taskRepository;
        }

        public void Execute(Domain.ValueObjects.TaskId taskId)
        {
            var task = _taskRepository.FindById(taskId);
            if (task == null)
            {
                throw new ArgumentException("Task not found.");
            }
            _taskRepository.Delete(taskId);
        }
    }
}
