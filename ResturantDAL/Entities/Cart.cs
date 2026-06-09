namespace ResturantDAL.Entities
{
    public class Cart
    {
        /*-----------------------------------------------------*/
        public int Id { set; get; }
        /*-----------------------------------------------------*/
        public string UserId { set; get; }
        public virtual User User { set; get; }
        /*-----------------------------------------------------*/
        public ICollection<CartProduct> CartProducts { get; set; } = new HashSet<CartProduct>();
        /*-----------------------------------------------------*/
    }
}
