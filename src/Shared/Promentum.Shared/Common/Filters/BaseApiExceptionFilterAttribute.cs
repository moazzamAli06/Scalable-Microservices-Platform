using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;

namespace Promentum.Shared.Common.Filters
{
    /// <summary>
    /// Base exception filter attribute that provides common exception handling logic
    /// across all microservices. Each service can inherit from this and override
    /// specific exception handlers if needed.
    /// </summary>
    public abstract class BaseApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        protected readonly ILogger _logger;
        protected readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;

        protected BaseApiExceptionFilterAttribute(ILogger logger)
        {
            _logger = logger;
            _exceptionHandlers = new Dictionary<Type, Action<ExceptionContext>>
            {
                { typeof(NotFoundException), HandleNotFoundException },
                { typeof(ApiException), HandleApiException },
                { typeof(AlreadyExistsException), HandleAlreadyExistsException },
                { typeof(UpdateNotAllowedException), HandleUpdateNotAllowedException },
                { typeof(ForbiddenAccessException), HandleForbiddenAccessException },
                { typeof(DeleteFailureException), HandleDeletionFailedException },
            };
        }

        public override void OnException(ExceptionContext context)
        {
            _logger.LogError("Exception occurred: {Exception}", context.Exception);

            HandleException(context);

            base.OnException(context);
        }

        private void HandleException(ExceptionContext context)
        {
            Type type = context.Exception.GetType();
            if (_exceptionHandlers.ContainsKey(type))
            {
                _exceptionHandlers[type].Invoke(context);
                return;
            }

            if (!context.ModelState.IsValid)
            {
                HandleInvalidModelStateException(context);
                return;
            }

            HandleUnknownException(context);
        }

        private void HandleInvalidModelStateException(ExceptionContext context)
        {
            var details = new ValidationProblemDetails(context.ModelState)
            {
                Type = "Invalid Model State"
            };

            context.Result = new BadRequestObjectResult(details);
            context.ExceptionHandled = true;
        }

        protected virtual void HandleNotFoundException(ExceptionContext context)
        {
            var exception = context.Exception as NotFoundException;
            var details = new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "The specified resource was not found.",
                Detail = exception?.Message
            };

            context.Result = new NotFoundObjectResult(details);
            context.ExceptionHandled = true;
        }

        protected virtual void HandleApiException(ExceptionContext context)
        {
            var exception = context.Exception as ApiException;
            var details = new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "An error occurred while processing your request.",
                Detail = exception?.Message
            };

            context.Result = new ObjectResult(details)
            {
                StatusCode = exception?.StatusCode ?? 500
            };

            context.ExceptionHandled = true;
        }

        protected virtual void HandleAlreadyExistsException(ExceptionContext context)
        {
            var exception = context.Exception as AlreadyExistsException;
            var details = new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                Title = "The specified resource already exists.",
                Detail = exception?.Message
            };

            context.Result = new ConflictObjectResult(details);
            context.ExceptionHandled = true;
        }

        protected virtual void HandleUpdateNotAllowedException(ExceptionContext context)
        {
            var exception = context.Exception as UpdateNotAllowedException;
            var details = new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                Title = "Update not allowed.",
                Detail = exception?.Message
            };

            context.Result = new ForbidResult();
            context.ExceptionHandled = true;
        }

        protected virtual void HandleForbiddenAccessException(ExceptionContext context)
        {
            var exception = context.Exception as ForbiddenAccessException;
            var details = new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                Title = "Access forbidden.",
                Detail = exception?.Message
            };

            context.Result = new ForbidResult();
            context.ExceptionHandled = true;
        }

        protected virtual void HandleDeletionFailedException(ExceptionContext context)
        {
            var exception = context.Exception as DeleteFailureException;
            var details = new ProblemDetails()
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Deletion failed.",
                Detail = exception?.Message
            };

            context.Result = new BadRequestObjectResult(details);
            context.ExceptionHandled = true;
        }

        protected virtual void HandleUnknownException(ExceptionContext context)
        {
            var details = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Title = "An error occurred while processing your request.",
                Status = 500,
                Detail = "An unexpected error occurred. Please try again later."
            };

            context.Result = new ObjectResult(details)
            {
                StatusCode = 500
            };

            context.ExceptionHandled = true;
        }
    }
}
