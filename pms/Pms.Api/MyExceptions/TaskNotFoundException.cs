namespace Pms.Api.MyExceptions
{
    public class TaskNotFoundException : Exception
    {
        public TaskNotFoundException(int id)
            : base($"Task with Id {id} was not found.") { }
    }
}
