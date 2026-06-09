using ResturantBL.DTOs;
using System.ComponentModel.DataAnnotations;

namespace ResturantPL.ViewModel.Cart
{
    public record CartOrderVM([Required] int UserId);
    
}
