using ResturantDAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Mapping
{
    public static class CartProductMapping
    {
        public static OrderProduct ToOrderProduct(this CartProduct cartproduct)
        {
            return new OrderProduct() { Quantity = cartproduct.Quantity,Price = cartproduct.Product.Price, ProductId = cartproduct.ProductId };
        }
    }
}
