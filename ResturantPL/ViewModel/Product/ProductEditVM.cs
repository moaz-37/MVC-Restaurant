using ResturantBL.DTOs;

namespace ResturantPL.ViewModel.Product
{
    public record ProductEditVM(int Id, string Name, decimal Price, int CategoryId, string ImageURL, IEnumerable<CategoryDTO> Categories, IFormFile? ImageFile);

}
