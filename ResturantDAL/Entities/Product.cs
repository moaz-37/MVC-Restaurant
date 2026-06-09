using System.ComponentModel.DataAnnotations;

namespace ResturantDAL.Entities
{
    public class Product
    {
        /*-----------------------------------------------------*/
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string ImageURL { get; set; }
        public decimal Price { get; set; }
        /*-----------------------------------------------------*/
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
        /*-----------------------------------------------------*/
        public ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
        /*-----------------------------------------------------*/
        public ICollection<CartProduct> CartProducts { get; set; } = new HashSet<CartProduct>();

        /*-----------------------------------------------------*/

    }
}
