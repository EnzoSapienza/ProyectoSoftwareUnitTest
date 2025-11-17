namespace Application.Exceptions
{
    public class ExceptionBadRequest : AbstractException
    {
        public ExceptionBadRequest(string message) : base(message)
        {
        }

        public ExceptionBadRequest(string message, Exception innerException) : base(message, innerException)
        {
        }

        public override int StatusCode => 400;
    }
}
