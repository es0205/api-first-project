using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public record OrderItemsDto(
        int Id,
        int OrderId,
        int ProductId,
        int Quantity,
        decimal Price
    );

}
