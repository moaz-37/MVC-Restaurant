using ResturantBL.DTOs;
using System.ComponentModel.DataAnnotations;

namespace ResturantPL.ViewModel.Product
{
    public record ProductCreateVM(int Id, [Required] string Name, [Required] decimal Price, int CategoryId, [Required] string ImageURL, IEnumerable<CategoryDTO> Categories, IFormFile? ImageFile);
}