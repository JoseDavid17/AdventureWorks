using AdventureWorks.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace AdventureWorks.Api.Filters;

public class IdempotentAttribute : Attribute, IAsyncActionFilter
{
    private const string HeaderName = "X-Idempotency-Key";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var keyValues) || string.IsNullOrWhiteSpace(keyValues.FirstOrDefault()))
        {
            context.Result = new BadRequestObjectResult(new { message = $"El encabezado '{HeaderName}' es obligatorio para esta operación." });
            return;
        }

        string idempotencyKey = keyValues.FirstOrDefault()!;
        var idempotencyService = context.HttpContext.RequestServices.GetRequiredService<IIdempotencyService>();

        var cachedResponse = await idempotencyService.GetResponseAsync(idempotencyKey, context.HttpContext.RequestAborted);
        if (cachedResponse is not null)
        {
            context.Result = new ContentResult
            {
                StatusCode = cachedResponse.StatusCode,
                Content = cachedResponse.ResponseBody,
                ContentType = "application/json"
            };
            return;
        }

        var executedContext = await next();

        if (executedContext.Result is ObjectResult objectResult && objectResult.StatusCode >= 200 && objectResult.StatusCode < 300)
        {
            int statusCode = objectResult.StatusCode ?? 200;
            string responseBody = JsonSerializer.Serialize(objectResult.Value);

            await idempotencyService.SaveResponseAsync(
                idempotencyKey,
                context.HttpContext.Request.Path,
                statusCode,
                responseBody,
                context.HttpContext.RequestAborted);
        }
    }
}
