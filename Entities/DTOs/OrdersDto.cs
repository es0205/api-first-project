using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public record OrdersDto(
        int Id,
        string CustomerName,
        string CustomerEmail,
        string CustomerPhone,
        string CustomerAddress,
        DateTime OrderDate,
        decimal TotalAmount
    );


}
