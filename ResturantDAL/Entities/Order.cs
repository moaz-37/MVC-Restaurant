using ResturantDAL.Entities.enums;

namespace ResturantDAL.Entities
{
    public class Order
    {
        /*-----------------------------------------------------*/
        public int Id { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt{ get; set; }
        public decimal TotalPrice { get; set; }
        /*-----------------------------------------------------*/
        public string UserId { get; set; }
        public virtual User User { get; set; }
        /*-----------------------------------------------------*/
        public ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
        /*-----------------------------------------------------*/
    }
}
