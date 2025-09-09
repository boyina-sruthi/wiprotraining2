using Microsoft.AspNetCore.Mvc;
using Pms.Api.Models;
using Pms.Api.Repositories;
using Pms.Api.Dtos;

namespace Pms.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository _repository;

        public ProjectsController(IProjectRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<ActionResult<ProjectReadDto>> Create(ProjectCreateDto dto)
        {
            var project = new Project
            {
                ProjectName = dto.ProjectName,
                Description = dto.Description,
                StartDate = dto.StartDate,
                Status = dto.Status
            };

             if (dto.EmployeeIds != null)
             {
                 project.Employees = (await _repository.GetEmployeesByIdsAsync(dto.EmployeeIds)).ToList();
             }

            // if (dto.Tasks != null)
            // {
            //     project.Tasks = dto.Tasks.Select(t => new TaskItem
            //     {
            //         TaskName = t.TaskName,
            //         EmployeeId = t.EmployeeId,
            //         Status = t.Status
            //     }).ToList();
            // }

            await _repository.CreateProjectAsync(project);

            var result = new ProjectReadDto
            {
                Id = project.Id,
                ProjectName = project.ProjectName,
                Description = project.Description,
                StartDate = project.StartDate,
                Status = project.Status,
                Tasks = project.Tasks.Select(t => new TaskReadDto
                {
                    Id = t.Id,
                    TaskName = t.TaskName,
                    Status = t.Status
                }).ToList(),
                Employees = project.Employees.Select(e => new EmployeeReadDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Designation = e.Designation,
                    Gender = e.Gender,
                    Salary = e.Salary
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPut("{projectId}/assign/{employeeId}")]
        public async Task<IActionResult> AssignEmployee(int projectId, int employeeId)
        {
            await _repository.AssignProjectToEmployeeAsync(projectId, employeeId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteProjectAsync(id);
            return NoContent();
        }
    }
}
