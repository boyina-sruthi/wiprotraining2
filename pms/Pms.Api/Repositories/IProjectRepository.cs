using Pms.Api.Models;
namespace Pms.Api.Repositories;

public interface IProjectRepository
{
  Task<bool> CreateEmployeeAsync(Employee emp);
  Task<bool> CreateProjectAsync(Project pj);
  Task<bool> CreateTaskAsync(TaskItem task);
  Task<bool> AssignProjectToEmployeeAsync(int projectId, int employeeId);
  Task<bool> AssignTaskInProjectToEmployeeAsync(int taskId, int projectId, int employeeId);
  Task<bool> DeleteEmployeeAsync(int userId);
  Task<bool> DeleteProjectAsync(int projectId);
  Task<IReadOnlyList<TaskItem>> GetAllTasksAsync(int empId, int projectId);
   Task<IReadOnlyList<Employee>> GetEmployeesByIdsAsync(IEnumerable<int> ids);
    
}
