namespace Pms.Api.Dtos
{
    public class TaskCreateDto
    {
        public string TaskName { get; set; } = "";
        public int ProjectId { get; set; }        // ← Make sure this is present
        public int? EmployeeId { get; set; }
        public string Status { get; set; } = "Assigned";
    }
}
