using Ecommerce.Domain.Entities.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Contracts
{
    public interface IBasketRepo
    {
        Task<CustomerBasket?> GetCustomerBasketAsync(string basketId);
        Task<CustomerBasket?> CreateOrUpdateCustomerBasketAsync(CustomerBasket basket , TimeSpan timeToLive = default);
        Task<bool> DeleteCustomerBasketAsync(string basketId);
    }
}
