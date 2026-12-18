namespace TodoApi.Constants
{
    public static class TodoMessages
    {
        public static class Errors
        {
            public const string TodoNotFound = "Todo with ID {0} was not found.";
            public const string DuplicateTitle = "A todo with the title '{0}' already exists.";
        }
    }
}