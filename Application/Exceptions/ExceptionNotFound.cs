namespace Application.Exceptions
{
    public class ExceptionNotFound : AbstractException
    {
        public ExceptionNotFound(string message) : base(message)
        {
        }

        public ExceptionNotFound(string message, Exception innerException) : base(message, innerException)
        {
        }

        public override int StatusCode => 404;
    }
}
