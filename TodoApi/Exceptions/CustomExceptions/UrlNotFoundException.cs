using TodoApi.Constants;

namespace TodoApi.Exceptions.CustomExceptions
{
    public class UrlNotFoundException : Exception
    {
        public UrlNotFoundException(string path)
            : base(string.Format(AppMessages.Errors.UrlNotFound, path)) { }
    }
}