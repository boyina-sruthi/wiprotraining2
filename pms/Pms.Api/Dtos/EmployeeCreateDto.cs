namespace Pms.Api.Dtos
{
    public class EmployeeCreateDto
    {
        public string Name { get; set; } = "";
        public string Designation { get; set; } = "";
        public string Gender { get; set; } = "";
        public decimal Salary { get; set; }
    }
}
