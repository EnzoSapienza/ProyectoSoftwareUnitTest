namespace Application.Exceptions
{
    public class ExceptionForbidden : AbstractException
    {
        public ExceptionForbidden(string message) : base(message) { }
        public ExceptionForbidden(string message, Exception inner) : base(message, inner) { }
        public override int StatusCode => 403;
    }
}
