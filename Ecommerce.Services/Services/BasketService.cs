using Ecommerce.Domain.Contracts;
using Ecommerce.Domain.Entities.BasketModule;
using Ecommerce.Services.Exceptions;
using Ecommerce.ServicesAbstraction.Services;
using Ecommerce.Shared.DTOs.BasketDTOs;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepo _basketRepo;

        public BasketService(IBasketRepo basketRepo)
        {
            _basketRepo = basketRepo;
        }


        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var mappedBasket = basket.Adapt<CustomerBasket>();
            var createdBasket = await _basketRepo.CreateOrUpdateCustomerBasketAsync(mappedBasket);
            return createdBasket.Adapt<BasketDTO>();

        }

        public async Task<bool> DeleteBasketAsync(string basketId)
        {
            return await _basketRepo.DeleteCustomerBasketAsync(basketId);
        }

        public async Task<BasketDTO> GetBasketByIdAsync(string basketId)
        {
            var Basket = await _basketRepo.GetCustomerBasketAsync(basketId);
            if (Basket == null)
                throw new BasketNotFoundException(basketId);
            return Basket.Adapt<BasketDTO>();
        }
    }
}
