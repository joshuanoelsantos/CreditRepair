using CreditRepair.Core.Exceptions;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace CreditRepair.Web.App_Start
{
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            string message;
            HttpStatusCode statusCode;

            if (context.Exception is EntityNotFoundException)
            {
                message = context.Exception.Message;
                statusCode = HttpStatusCode.NotFound;
            }
            else if (context.Exception is DomainValidationException)
            {
                message = context.Exception.Message;
                statusCode = HttpStatusCode.BadRequest;
            }
            else
            {
                message = "An unexpected error occurred.";
                statusCode = HttpStatusCode.InternalServerError;
            }

            context.Response = context.Request.CreateErrorResponse(
                HttpStatusCode.InternalServerError,
                message
            );

            context.Response.StatusCode = statusCode;
        }
    }
}