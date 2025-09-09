namespace Pms.Api.Dtos
{
    public class ProjectReadDto
    {
        public int Id { get; set; }
        public string ProjectName { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime StartDate { get; set; }
        public string Status { get; set; } = "";

        public List<TaskReadDto>? Tasks { get; set; }
        public List<EmployeeReadDto>? Employees { get; set; }
    }
}
