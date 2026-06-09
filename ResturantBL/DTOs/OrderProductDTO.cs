using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.DTOs
{
    public record OrderProductDTO(int ProductId, Status Status, decimal Price, int Quantity);
    
}
