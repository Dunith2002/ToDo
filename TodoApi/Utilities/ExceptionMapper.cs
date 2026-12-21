using System.Data.Common;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using TodoApi.Constants;
using TodoApi.Exceptions.CustomExceptions;
using TodoApi.Models;

namespace TodoApi.Utilities
{
    public static class ExceptionMapper
    {
        public static (ErrorDetails errorDetails, int statusCode) MapException(Exception exception, string requestPath)
        {
            var errorDetails = new ErrorDetails
            {
                Timestamp = DateTime.UtcNow,
                Details = requestPath
            };

            int statusCode;

           
            switch (exception)
            {
                
                case ResourceNotFoundException notFound:
                    statusCode = (int)HttpStatusCode.NotFound;               // 404
                    errorDetails.Message = notFound.Message;
                    errorDetails.ErrorReason = "RESOURCE_NOT_FOUND";
                    break;

                case UrlNotFoundException urlNotFound:
                    statusCode = (int)HttpStatusCode.NotFound;               // 404
                    errorDetails.Message = urlNotFound.Message;
                    errorDetails.ErrorReason = "URL_NOT_FOUND";
                    break;

                case DuplicateTodoException duplicate:
                    statusCode = (int)HttpStatusCode.Conflict;               // 409
                    errorDetails.Message = duplicate.Message;
                    errorDetails.ErrorReason = "DUPLICATE_TODO";
                    break;

                case ResourceConflictException conflict:                     
                    statusCode = (int)HttpStatusCode.Conflict;               // 409
                    errorDetails.Message = conflict.Message;
                    errorDetails.ErrorReason = "RESOURCE_CONFLICT";
                    break;

                case ArgumentException arg:
                    statusCode = (int)HttpStatusCode.BadRequest;             // 400
                    errorDetails.Message = arg.Message;
                    errorDetails.ErrorReason = "INVALID_ARGUMENT";
                    break;

                
                case DbUpdateException { InnerException: OracleException { Number: 1 } }:
                    statusCode = (int)HttpStatusCode.Conflict;               // 409
                    errorDetails.Message = "A record with the same unique value already exists.";
                    errorDetails.ErrorReason = "UNIQUE_CONSTRAINT_VIOLATION";
                    break;

                
                case DbUpdateException { InnerException: OracleException { Number: 2291 } }:
                    statusCode = (int)HttpStatusCode.NotFound;               // 404
                    errorDetails.Message = "The related record does not exist.";
                    errorDetails.ErrorReason = "PARENT_NOT_FOUND";
                    break;

                
                case DbUpdateException { InnerException: OracleException { Number: 2292 } }:
                    statusCode = (int)HttpStatusCode.Conflict;               // 409
                    errorDetails.Message = "This record is still used by other records and cannot be deleted.";
                    errorDetails.ErrorReason = "CHILD_RECORDS_EXIST";
                    break;

          
                case DbUpdateException:
                case DbException:                                           
                    statusCode = (int)HttpStatusCode.InternalServerError;    // 500
                    errorDetails.Message = AppMessages.Errors.DatabaseError; 
                    errorDetails.ErrorReason = "DATABASE_OPERATION_FAILED";
                    break;

                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;    // 500
                    errorDetails.Message = AppMessages.Errors.UnexpectedError;
                    errorDetails.ErrorReason = "INTERNAL_SERVER_ERROR";
                    break;
            }

            errorDetails.ResponseCode = statusCode;
            return (errorDetails, statusCode);
        }
    }
}