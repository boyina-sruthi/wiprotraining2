using Microsoft.EntityFrameworkCore;
using Pms.Api.Data;
using Pms.Api.Models;

namespace Pms.Api.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly PmsDbContext _context;

        public ProjectRepository(PmsDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateEmployeeAsync(Employee emp)
        {
            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CreateProjectAsync(Project pj)
        {
            _context.Projects.Add(pj);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CreateTaskAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignProjectToEmployeeAsync(int projectId, int employeeId)
        {
            var project = await _context.Projects
                .Include(p => p.Employees)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) throw new Exception("Project not found");

            var emp = await _context.Employees.FindAsync(employeeId);
            if (emp == null) throw new Exception("Employee not found");

            project.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignTaskInProjectToEmployeeAsync(int taskId, int projectId, int employeeId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null) throw new Exception("Task not found");

            task.ProjectId = projectId;
            task.EmployeeId = employeeId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEmployeeAsync(int userId)
        {
            var emp = await _context.Employees.FindAsync(userId);
            if (emp == null) throw new Exception("Employee not found");

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            var pj = await _context.Projects.FindAsync(projectId);
            if (pj == null) throw new Exception("Project not found");

            _context.Projects.Remove(pj);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IReadOnlyList<TaskItem>> GetAllTasksAsync(int empId, int projectId)
        {
            return await _context.Tasks
                .Where(t => t.EmployeeId == empId && t.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Employee>> GetEmployeesByIdsAsync(IEnumerable<int> ids)
        {
            return await _context.Employees
                .Where(e => ids.Contains(e.Id))
                .ToListAsync();
        }
    }
}
