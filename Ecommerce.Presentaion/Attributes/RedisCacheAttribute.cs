using Ecommerce.ServicesAbstraction.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Presentaion.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Here you can add logic to handle Redis caching before and after the action executes.
            var cachingService  = context.HttpContext.RequestServices.GetRequiredService<ICachingService>();
            var cacheKey = CachingKey(context.HttpContext.Request);
            // For example, you might check if the response is already cached in Redis,
            // and if so, return it directly without executing the action.
            var result  = await cachingService.GetAsync(cacheKey);
            if(result is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = result,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            var actionExecutedContext = await next.Invoke();
            if (actionExecutedContext.Result is OkObjectResult okObjectResult)
            {
                await cachingService.SetAsync(cacheKey, okObjectResult.Value!, TimeSpan.FromMinutes(5));
            }
            // After the action executes, you could store the result in Redis for future requests.
            await next();
        }
        private string CachingKey(HttpRequest req)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append(req.Path);
            foreach (var query in req.Query.OrderBy(q => q.Key))
            {
                keyBuilder.Append($"|{query.Key}-{query.Value}");
            }
            return keyBuilder.ToString();
        }
    }
}
