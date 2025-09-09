using Microsoft.AspNetCore.Mvc;
using Pms.Api.Models;
using Pms.Api.Repositories;
using Pms.Api.Dtos;

namespace Pms.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IProjectRepository _repository;

        public EmployeesController(IProjectRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeReadDto>> Create(EmployeeCreateDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Designation = dto.Designation,
                Gender = dto.Gender,
                Salary = dto.Salary
            };

            await _repository.CreateEmployeeAsync(employee);

            var result = new EmployeeReadDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Designation = employee.Designation,
                Gender = employee.Gender,
                Salary = employee.Salary
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteEmployeeAsync(id);
            return NoContent();
        }
    }
}
