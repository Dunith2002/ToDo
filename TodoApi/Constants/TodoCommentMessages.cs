namespace TodoApi.Constants
{
    public static class TodoCommentMessages
    {
        public static class Errors
        {
            public const string CommentNotFound = "Comment with ID {0} was not found for todo {1}.";
            public const string TodoHasComments = "Todo with ID {0} has {1} comment(s). Delete them before deleting the todo.";
        }
    }
}