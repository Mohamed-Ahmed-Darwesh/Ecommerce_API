using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Shared.DTOs.BasketDTOs
{
    public record BasketItemDTO(int Id,
        string ProductName,
        string PictureUrl,
        [Range(0.01, double.MaxValue)]
        decimal Price,
        [Range(1, 100)]
        int Quantity);
}

