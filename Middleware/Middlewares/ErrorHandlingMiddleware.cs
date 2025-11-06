using Microsoft.AspNetCore.Mvc;
using Middleware.ErrorHandling;
using System.Text.Json;

namespace Middleware.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;


        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task Invoke(HttpContext context, ErrorFormatterContext formatter)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var clientType = context.Request.Headers["X-Client-Type"].FirstOrDefault() ?? "Mobile";


                var result = formatter.Format(ex, clientType);


                context.Response.Clear();
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (result as ObjectResult)?.StatusCode ?? 200;


                var json = JsonSerializer.Serialize(((ObjectResult)result).Value);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
