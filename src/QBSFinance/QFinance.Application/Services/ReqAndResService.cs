using Microsoft.AspNetCore.Http.HttpResults;
using QFinance.Application.Interfaces;
using QFinance.Domain.CommonModel;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Services
{
    public class ReqAndResService : IReqAndResService
    {
        private readonly IApplicationMessageRepository _applicationMessageRepo;
        public ReqAndResService(IApplicationMessageRepository applicationMessageRepo)
        {
            _applicationMessageRepo = applicationMessageRepo;
        }

        public async Task<ApiResponse<T>> Success<T>(int messageCode, T data)
        {
            var appMessage = await GetApplicationMessage(messageCode);
            if(appMessage == null)
            {
                return new ApiResponse<T>
                {
                    Status = true,

                    MessageCode = 0,
                    Message = "Unknown message",
                    Data = data
                };
            }
            return new ApiResponse<T>
            {
                Status = appMessage.Status,
                MessageCode = appMessage.MessageCode,
                Message = appMessage.Message,
                Data = data
            };
        }


        public async Task<ApiResponse<T?>> Failure<T>(int messageCode, T? data)
        {
            var appMessage = await GetApplicationMessage(messageCode);
            if (appMessage == null)
            {
                return new ApiResponse<T?>
                {
                    Status = false,
                    MessageCode = 0,
                    Message = "Unknown message",
                    Data = data
                };
            }
            return new ApiResponse<T?>
            {
                Status = appMessage.Status,

                MessageCode = appMessage.MessageCode,
                Message = appMessage.Message,
                Data = data
            };
        }

       

        private async Task<ApplicationMessageTemplete> GetApplicationMessage(int messageCode)
        {
            var message = await _applicationMessageRepo.FindFirstOrDefaultAsync(x => x.MessageCode == messageCode);
            if (message == null)
            {
                return new ApplicationMessageTemplete
                {
                    MessageCode = messageCode,
                    Message = "Undefined message code"
                };
            }
            return message;
        }
    }
}
