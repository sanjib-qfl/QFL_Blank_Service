using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Extensions.Logging;
using Npgsql.Replication;
using QFinance.Application.RedisService;
using QFinance.Domain.CommonModel;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.ReadDB.IRepositories;
using System.Net;
using System.Text.Json;

namespace QFinance.Infrastructure.Middleware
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

        public async Task InvokeAsync(HttpContext context, IRedisCasheService applicationMessage)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await HandleExceptionAsync(context, ex, applicationMessage);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception, IRedisCasheService applicationMessageRepo)
        {
            //int statusCode = 500;
            int messageCode = 0;
            string message = "Internal Server Error";

            if (exception is AppException appEx)
            {
                messageCode = appEx.MessageCode;

                var appMessageList = await applicationMessageRepo.GetAsync<List<ApplicationMessageTemplete>>("App_Messages");
                var appMessage = appMessageList?.FirstOrDefault(m => m.MessageCode == messageCode);

                if (appMessage != null)
                {
                    message = appMessage.Message;
                }

                HttpStatusCode statusCode = exception switch
                {
                    BadRequestException => HttpStatusCode.BadRequest,
                    UnauthorizedException => HttpStatusCode.Unauthorized,
                    ForbiddenException => HttpStatusCode.Forbidden,
                    NotFoundException => HttpStatusCode.NotFound,
                    _ => HttpStatusCode.InternalServerError
                };

                var response = ApiResponse<string>.Fail(message, appMessage.MessageCode);

                var result = JsonSerializer.Serialize(response);

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)statusCode;

                await context.Response.WriteAsync(result);
            }
            
        }
    }

    public class AppException : Exception
    {
        public int MessageCode { get; }

        public AppException(int messageCode)
        {
            MessageCode = messageCode;
        }
    }

    public class BadRequestException : AppException
    {
        public BadRequestException(int messageCode) : base(messageCode) { }
    }

    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(int MessageCode) : base(MessageCode) { }
    }

    public class ForbiddenException : AppException
    {
        public ForbiddenException(int MessageCode) : base(MessageCode) { }
    }

    public class NotFoundException : AppException
    {
        public NotFoundException(int MessageCode) : base(MessageCode) { }
    }

    public class InternalServerException : Exception
    {
        public int MessageCode { get; }
        public InternalServerException(int messageCode) { MessageCode = messageCode; }
    }

}
