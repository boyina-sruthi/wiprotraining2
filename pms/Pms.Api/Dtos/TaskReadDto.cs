namespace Pms.Api.Dtos
{
    public class TaskReadDto
    {
        public int Id { get; set; }
        public string TaskName { get; set; } = "";
        public string Status { get; set; } = "";
        public string? EmployeeName { get; set; }   // joined info
    }
}
