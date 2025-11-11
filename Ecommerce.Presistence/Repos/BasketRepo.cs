using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce.Persistence.Repos
{
    public class BasketRepo : IBasketRepo
    {
        private readonly IDatabase _Database;

        public BasketRepo(IConnectionMultiplexer connection)
        {
            _Database = connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdateCustomerBasketAsync(CustomerBasket basket, TimeSpan timeToLive = default)
        {
            var JsonBasket = JsonSerializer.Serialize(basket);
            bool isCreated = 
                await _Database.StringSetAsync(basket.Id, JsonBasket, 
                (timeToLive == default) ? TimeSpan.FromDays(7) : timeToLive);
            if (isCreated)
            { 
                return await GetCustomerBasketAsync(basket.Id);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DeleteCustomerBasketAsync(string basketId)
        {
          return await _Database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetCustomerBasketAsync(string basketId)
        {
            var Basket = await   _Database.StringGetAsync(basketId);
            if (Basket.IsNullOrEmpty)
                return null;
            else
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);

        }
    }
}
