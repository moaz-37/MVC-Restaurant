using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ResturantDAL.Entities;

namespace ResturantDAL.Context
{
    public class AppContextDb : IdentityDbContext<User,Role,string>
    {
        public AppContextDb(DbContextOptions options) : base(options)
        {
        }

        protected AppContextDb()
        {
        }
        public virtual DbSet<CartProduct> CartProducts { get; set; }
        public virtual DbSet<Cart> Carts { get; set; }
        public virtual DbSet<OrderProduct> OrderProducts { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>(c => c.UserId);
            modelBuilder.Entity<OrderProduct>()
                .Property(o => o.Price)
                .HasColumnType("decimal(10,2)");
        }

    }
}
