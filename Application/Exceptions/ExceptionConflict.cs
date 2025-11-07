namespace Application.Interfaces
{
    public class ExceptionConflict : Exception
    {
        public ExceptionConflict(string message) : base(message) { }
        public ExceptionConflict(string message, Exception inner) : base(message, inner) { }
    }
}
