namespace Pms.Api.MyExceptions
{
    public class EmployeeNotFoundException : Exception
    {
        public EmployeeNotFoundException(int id)
            : base($"Employee with Id {id} was not found.") { }
    }
}
