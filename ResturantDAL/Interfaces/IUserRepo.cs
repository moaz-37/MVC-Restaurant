using ResturantDAL.Entities;

namespace ResturantDAL.Interfaces
{
    public interface IUserRepo : IGenericRepo<User>
    {
        Task<User?> GetByUsername(string username);
        Task<User?> GetUserWithCart(int userId);
    }
}