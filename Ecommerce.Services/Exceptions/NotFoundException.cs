using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services.Exceptions
{
    public abstract class NotFoundException(string Message) : Exception(Message)
    {
    }
    public sealed class ProductNotFoundException(int productId) : NotFoundException($"Product with Id {productId} was not found.")
    {
    }
    public sealed class BasketNotFoundException(string basketId) : NotFoundException($"Basket with Id {basketId} was not found.")
    {
    }
}
