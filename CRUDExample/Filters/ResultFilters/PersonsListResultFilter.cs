using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ResultFilters
{
    public class PersonsListResultFilter(ILogger<PersonsListResultFilter> logger) : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            logger.LogInformation("{FilterName}: {MethodName} called. - before", nameof(PersonsListResultFilter), nameof(OnResultExecutionAsync));
            context.HttpContext.Response.Headers["X-Last-Modified"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            await next();
            logger.LogInformation("{FilterName}: {MethodName} called. - after", nameof(PersonsListResultFilter), nameof(OnResultExecutionAsync));

        }
    }
}
