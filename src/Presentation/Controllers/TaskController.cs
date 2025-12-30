using Application.UseCases;
using Microsoft.AspNetCore.Mvc;
using Presentation.Dtos;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase    
    {
        private readonly GetTasksByStatus _getTaskByStatus;
        private readonly UpdateTaskStatus _updateTaskStatus;
        private readonly DeleteTask _deleteTask;
        private readonly CreateTask _createTask;

        public TaskController(
            GetTasksByStatus getTaskByStatus,
            UpdateTaskStatus updateTaskStatus,
            DeleteTask deleteTask,
            CreateTask createTask)
        {
            _getTaskByStatus = getTaskByStatus;
            _updateTaskStatus = updateTaskStatus;
            _deleteTask = deleteTask;
            _createTask = createTask;
        }

        [HttpPost]
        public IActionResult Create(HttpTaskRequest request)
        {
            try
            {
                var result = _createTask.Execute(new Application.Dtos.CreateTaskRequest
                {
                    Title = request.Title,
                    Description = request.Description
                });
                if (result == null)
                {
                    return BadRequest("Failed to create task.");
                }
                return CreatedAtAction(nameof(Create), new { status = result.Status }, result);
            } catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(Guid id, string status)
        {
            try
            {
                _updateTaskStatus.Execute(new Domain.ValueObjects.TaskId(id), status);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("status/{status}")]
        public IActionResult GetByStatus(string status)
        {
            var tasks = _getTaskByStatus.Execute(status);
            return Ok(tasks);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            _deleteTask.Execute(new Domain.ValueObjects.TaskId(Guid.Parse(id)));
            return NoContent();
        }
    }
}
