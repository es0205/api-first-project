using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public record ProductsDto(
        int Id,
        string Name,
        string Description,
        decimal Price,
        int CategoryId,
        string CategoryName
    );

}
