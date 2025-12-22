using Microsoft.AspNetCore.Mvc.Filters;

namespace CRUDExample.Filters.ActionFilters
{
    public class ResponseHeaderFilterFactoryAttribute(string key, string value, int order) : Attribute, IFilterFactory
    {
        public bool IsReusable => false;

        public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
        {
            // return filter object
            var filter = serviceProvider.GetRequiredService<ResponseHeaderActionFilter>();
            filter.Key = key;
            filter.Value = value;
            filter.Order = order;
            return filter;
        }
    }
    public class ResponseHeaderActionFilter(ILogger<ResponseHeaderActionFilter> logger) : IAsyncActionFilter, IOrderedFilter
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public int Order { get; set; }


        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            logger.LogInformation("ResponseHeaderActionFilter executing - adding header {Key}: {Value}", Key, Value);
            context.HttpContext.Response.Headers.Add(Key, Value);

            await next();

            logger.LogInformation("ResponseHeaderActionFilter executed");
        }
    }
}
