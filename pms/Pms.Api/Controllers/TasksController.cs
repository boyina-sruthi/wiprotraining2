using Microsoft.AspNetCore.Mvc;
using Pms.Api.Models;
using Pms.Api.Repositories;
using Pms.Api.Dtos;

namespace Pms.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IProjectRepository _repository;

        public TasksController(IProjectRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<ActionResult<TaskReadDto>> Create(TaskCreateDto dto)
        {
            var task = new TaskItem
            {
                TaskName = dto.TaskName,
                ProjectId = dto.ProjectId,
                EmployeeId = dto.EmployeeId,
                Status = dto.Status
            };

            await _repository.CreateTaskAsync(task);

            var result = new TaskReadDto
            {
                Id = task.Id,
                TaskName = task.TaskName,
                Status = task.Status
            };

            return Ok(result);
        }

        [HttpPut("{taskId}/assign/{projectId}/{employeeId}")]
        public async Task<IActionResult> AssignTask(int taskId, int projectId, int employeeId)
        {
            await _repository.AssignTaskInProjectToEmployeeAsync(taskId, projectId, employeeId);
            return NoContent();
        }

        [HttpGet("employee/{empId}/project/{projectId}")]
        public async Task<ActionResult<IReadOnlyList<TaskReadDto>>> GetAllTasks(int empId, int projectId)
        {
            var tasks = await _repository.GetAllTasksAsync(empId, projectId);

            var result = tasks.Select(t => new TaskReadDto
            {
                Id = t.Id,
                TaskName = t.TaskName,
                Status = t.Status
            }).ToList();

            return Ok(result);
        }
    }
}
