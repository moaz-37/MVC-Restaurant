using Microsoft.AspNetCore.Identity;
namespace ResturantDAL.Entities
{
    public class User : IdentityUser
    {
        /*-----------------------------------------------------*/
        public string? FullName { get; set; }
        /*-----------------------------------------------------*/
        public virtual Cart? Cart { get; set; }
        /*-----------------------------------------------------*/
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        /*-----------------------------------------------------*/
    }
}
