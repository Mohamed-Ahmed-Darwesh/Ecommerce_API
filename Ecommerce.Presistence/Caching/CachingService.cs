using Ecommerce.ServicesAbstraction.Services;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce.Persistence.Caching
{
    public class CachingService : ICachingService
    {
        private readonly IDatabase _database;
        private readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        public CachingService(IConnectionMultiplexer connectionMultiplexer)
        {
            _database = connectionMultiplexer.GetDatabase();
        }
        public async Task<string?> GetAsync(string key)
        {
            return await _database.StringGetAsync(key);
        }

        public async Task SetAsync(string key, object value, TimeSpan TimeToLive)
        {
            var SerializedValue = JsonSerializer.Serialize(value , _jsonSerializerOptions);
            await _database.StringSetAsync(key, SerializedValue, TimeToLive);
        }
    }
}
