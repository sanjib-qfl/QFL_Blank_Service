using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.CommonModel
{
    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public int MessageCode { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public static ApiResponse<T> Fail(string message, int MessageCode)
        {
            return new ApiResponse<T>
            {
                Status = false,
                Message = message,
                MessageCode = MessageCode
            };
        }

    }
}
