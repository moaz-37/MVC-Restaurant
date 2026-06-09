using ResturantDAL.Entities;

namespace ResturantPL.ViewModel.Product
{
    public record ProductVM(int Id, string Name, decimal Price, ResturantDAL.Entities.Category Category, string ImageURL);

}
