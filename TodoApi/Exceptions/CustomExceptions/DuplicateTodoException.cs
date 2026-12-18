namespace TodoApi.Exceptions.CustomExceptions
{
    public class DuplicateTodoException : Exception
    {
        public DuplicateTodoException(string message) : base(message) { }
        public DuplicateTodoException(string message, Exception innerException) : base(message, innerException) { }
    }
}