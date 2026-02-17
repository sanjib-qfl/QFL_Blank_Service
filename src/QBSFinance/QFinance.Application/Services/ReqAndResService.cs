using Microsoft.AspNetCore.Http.HttpResults;
using QFinance.Application.Interfaces;
using QFinance.Application.RedisService;
using QFinance.Domain.CommonModel;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.ReadDB.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Services
{
    public class ReqAndResService : IReqAndResService
    {
        private readonly IRedisCasheService _RedisService;
        public ReqAndResService(IRedisCasheService redisService)
        {
            _RedisService = redisService;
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
            var messageList = await _RedisService.GetAsync<List<ApplicationMessageTemplete>>("App_Messages");
            var message = messageList?.Find(m => m.MessageCode == messageCode);
            if (message == null)
            {
                return new ApplicationMessageTemplete();
            }
            return message;
        }
    }
}
