using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace SisCatV5Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Serilog.ILogger _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, Serilog.ILogger logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Something went wrong");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = _env.IsDevelopment()
                ? new ErrorDetails(context.Response.StatusCode, exception.Message, exception.StackTrace?.ToString())
                : new ErrorDetails(context.Response.StatusCode, "Internal Server Error");

            return context.Response.WriteAsync(response.ToString());
        }
    }

    public class ErrorDetails
    {
        public int StatusCode { get; }
        public string Message { get; }
        public string? StackTrace { get; }

        public ErrorDetails(int statusCode, string message, string? stackTrace = null)
        {
            StatusCode = statusCode;
            Message = message;
            StackTrace = stackTrace;
        }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
