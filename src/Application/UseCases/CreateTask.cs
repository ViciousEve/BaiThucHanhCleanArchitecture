using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Application.Ports;
using Domain.ValueObjects;
using MyTask = Domain.Entities.Task;

namespace Application.UseCases
{
    public class CreateTask
    {
        private readonly ITaskRepository _taskRepository;

        public CreateTask(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        // Implementation of the CreateTask use case would go here
        public TaskResponse? Execute(CreateTaskRequest task)
        {
            TaskId taskId = new TaskId(Guid.NewGuid());
            try
            {
                MyTask newTask = new MyTask(
                    id: taskId,
                    title: task.Title ?? throw new ArgumentNullException(nameof(task.Title)),
                    description: task.Description
                );
                _taskRepository.Save(newTask);

            }
            catch (Exception ex)
            {
                return null;

            }
            MyTask tsk = _taskRepository.FindById(taskId)!;
            return new TaskResponse
            {
                Id = tsk.Id.Value,
                Title = tsk.Title,
                Description = tsk.Description,
                Status = tsk.Status.ToString(),
                CreatedAt = tsk.CreatedAt
            };
        }
    }
}
