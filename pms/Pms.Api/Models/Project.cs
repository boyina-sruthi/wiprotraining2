namespace Pms.Api.Models;
public class Project {
  public int Id { get; set; }
  public string ProjectName { get; set; } = "";
  public string? Description { get; set; }
  public DateTime StartDate { get; set; }
  public string Status { get; set; } = "started"; // started/dev/build/test/deployed
  public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
  public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
