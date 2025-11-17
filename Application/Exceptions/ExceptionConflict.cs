namespace Application.Exceptions
{
    public class ExceptionConflict : AbstractException
    {
        public ExceptionConflict(string message) : base(message) { }
        public ExceptionConflict(string message, Exception inner) : base(message, inner) { }

        public override int StatusCode => 409;
    }
}
