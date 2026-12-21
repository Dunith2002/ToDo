using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoApi.Exceptions.CustomExceptions
{
    public class ResourceConflictException : Exception
    {
        public ResourceConflictException(string message) : base(message) { }
        public ResourceConflictException(string message, Exception innerException) : base(message, innerException) { }
    }
}