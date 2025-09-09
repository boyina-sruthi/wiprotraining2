using Microsoft.EntityFrameworkCore;
using Pms.Api.Models;

namespace Pms.Api.Data;
public class PmsDbContext : DbContext {
  public PmsDbContext(DbContextOptions<PmsDbContext> options) : base(options) { }
  public DbSet<Project> Projects => Set<Project>();
  public DbSet<Employee> Employees => Set<Employee>();
  public DbSet<TaskItem> Tasks => Set<TaskItem>();

  protected override void OnModelCreating(ModelBuilder b) {
    b.Entity<Project>().Property(p => p.ProjectName).IsRequired();
    b.Entity<Employee>().Property(e => e.Name).IsRequired();
    b.Entity<TaskItem>().Property(t => t.TaskName).IsRequired();
  }
}
