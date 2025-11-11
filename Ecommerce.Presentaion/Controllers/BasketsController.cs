using Ecommerce.ServicesAbstraction.Services;
using Ecommerce.Shared.DTOs.BasketDTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        [HttpGet]
        public async Task<ActionResult<BasketDTO>> GetBasketById(string basketId)
        {
            var basket = await _basketService.GetBasketByIdAsync(basketId);
            if (basket == null)
                return NotFound();
            return Ok(basket);
        }
        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket([FromBody] BasketDTO basketDto)
        {
            var updatedBasket = await _basketService.CreateOrUpdateBasketAsync(basketDto);
            return Ok(updatedBasket);
        }
        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id)
        {
            bool Result = await _basketService.DeleteBasketAsync(Id);
            return Ok(Result);
        }
    }
}
