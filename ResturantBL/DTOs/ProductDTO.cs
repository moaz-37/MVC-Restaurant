using ResturantDAL.Entities;

namespace ResturantBL.DTOs
{
    public record ProductDTO(int Id, string Name, string ImageURL, decimal Price, Category Category);
    public record ProductEditDTO(int Id, string Name, string ImageURL, decimal Price, int CategoryId);
    public record ProductCreateDTO(string Name, decimal Price, int CategoryId, string ImageURL);

}