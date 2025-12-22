using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ExceptionFilters
{
    public class HandleExceptionFilter(ILogger<HandleExceptionFilter> logger, IHostEnvironment hostEnvironment) : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            logger.LogError("{FilterName}: {MethodName} called.\nException occurred:{ExceptionType}\n{ExceptionMessage}", nameof(HandleExceptionFilter), nameof(OnException), context.Exception.GetType().Name, context.Exception.Message);

            if (hostEnvironment.IsDevelopment())
                context.Result = new ContentResult() { Content = context.Exception.ToString(), StatusCode = 500 };
        }
    }
}
