using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Application.RedisService
{
    public interface IRedisCasheService
    {
        Task SetAsync<T>(string key, T value, int minutes = 30);
        Task<T?> GetAsync<T>(string key);
        Task RemoveAsync(string key);
    }
}
