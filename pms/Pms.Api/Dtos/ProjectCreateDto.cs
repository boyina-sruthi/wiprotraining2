namespace Pms.Api.Dtos
{
    public class ProjectCreateDto
    {
        public string ProjectName { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime StartDate { get; set; }
        public string Status { get; set; } = "Started";

        // If you want to create tasks at the same time, allow a list of TaskCreateDto
        //public List<TaskCreateDto>? Tasks { get; set; }

        // Assign employees at creation (optional)
        public List<int>? EmployeeIds { get; set; }
    }
}
