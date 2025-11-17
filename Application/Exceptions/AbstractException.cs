namespace Application.Exceptions
{
    public abstract class AbstractException : Exception
    {
        public virtual int StatusCode { get => 500; }

        public AbstractException(string message) : base(message) { }

        public AbstractException(string message, Exception innerException) : base(message, innerException) { }
    }
}
