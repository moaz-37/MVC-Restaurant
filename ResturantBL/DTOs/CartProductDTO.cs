using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.DTOs
{
    public record CartProductDTO(int ProductId, string ProductName, int Quantity, decimal Price);
}
