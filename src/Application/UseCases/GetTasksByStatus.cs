using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Application.Ports;

namespace Application.UseCases
{
    public class GetTasksByStatus
    {
        private readonly ITaskRepository _taskRepository;
        public GetTasksByStatus(ITaskRepository taskRepository) 
        {
            _taskRepository = taskRepository;
        }

        public List<TaskResponse> Execute(string status)
        {
            var taskStatus = Enum.Parse<Domain.ValueObjects.TaskStatus>(status);
            var tasks = _taskRepository.FindByStatus(taskStatus);
            return tasks.Select(t => new TaskResponse
            {
                Id = t.Id.Value,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                CreatedAt = t.CreatedAt
            }).ToList();
        }
    }
}
