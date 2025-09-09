namespace Pms.Api.Dtos
{
    public class EmployeeReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Designation { get; set; } = "";
        public string Gender { get; set; } = "";
        public decimal Salary { get; set; }
    }
}
