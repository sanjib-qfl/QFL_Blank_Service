using QFinance.Domain.CommonModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.Interfaces
{
    public interface IReqAndResService
    {
        Task<ApiResponse<T>> Success<T>(int messageCode, T data);

        Task<ApiResponse<T?>> Failure<T>(int messageCode, T? data);

        

    }
}
