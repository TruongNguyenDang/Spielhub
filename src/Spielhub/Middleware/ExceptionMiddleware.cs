using System.Net;
using System.Text.Json;
using Spielhub.Exceptions;

namespace Spielhub.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }catch(Exception ex)
            {
                _logger.LogError($"Something went wrong: {ex}");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            // mac dinh loi 500
            int statusCode = (int) HttpStatusCode.InternalServerError;
            var message = "Internal server error.";

            // neu la loi nghiep vu tu throw ra
            if(ex is GlobalException globalEx)
            {
                statusCode = globalEx.StatusCode;
                message = globalEx.Message;
            }

            context.Response.StatusCode = statusCode;
            var result  = JsonSerializer.Serialize(new {statusCode, message});
            return context.Response.WriteAsync(result);
        }
    }
}

