namespace Pms.Api.Models;
public class Employee {
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public string Designation { get; set; } = "";
  public string Gender { get; set; } = "";
  public decimal Salary { get; set; }
  public int? ProjectId { get; set; }
  public Project? Project { get; set; }
  public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
