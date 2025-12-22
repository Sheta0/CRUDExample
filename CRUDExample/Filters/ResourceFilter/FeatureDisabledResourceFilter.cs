using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ResourceFilter
{
    public class FeatureDisabledResourceFilter(ILogger<FeatureDisabledResourceFilter> logger, bool isDisabled = true) : IAsyncResourceFilter
    {
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            logger.LogInformation("{FilterName}: {MethodName} called. - before", nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));
            if (isDisabled)
            {
                logger.LogInformation("{FilterName}: {MethodName} - feature is disabled, short-circuiting the pipeline.", nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));
                context.Result = new StatusCodeResult(StatusCodes.Status503ServiceUnavailable);
            }
            else
            {
                await next();
            }
            logger.LogInformation("{FilterName}: {MethodName} called. - after", nameof(FeatureDisabledResourceFilter), nameof(OnResourceExecutionAsync));
        }
    }
}
