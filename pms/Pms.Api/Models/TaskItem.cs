namespace Pms.Api.Models;
public class TaskItem {
  public int Id { get; set; }
  public string TaskName { get; set; } = "";
  public int ProjectId { get; set; }
  public Project? Project { get; set; }
  public int? EmployeeId { get; set; }
  public Employee? Employee { get; set; }
  public string Status { get; set; } = "Assigned"; // Assigned/Started/Completed
}
