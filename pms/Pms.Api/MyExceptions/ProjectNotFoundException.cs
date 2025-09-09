namespace Pms.Api.MyExceptions
{
    public class ProjectNotFoundException : Exception
    {
        public ProjectNotFoundException(int id)
            : base($"Project with Id {id} was not found.") { }
    }
}
