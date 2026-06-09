using ResturantBL.DTOs;
using ResturantDAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Mapping
{
    public static class ProductMapping
    {
        public static ProductDTO ToDTO(this Product product)
        {
            return new ProductDTO(product.Id, product.Name, product.ImageURL, product.Price, product.Category);
        }
        public static Product ToEntity(this ProductCreateDTO productDTO)
        {
            return new Product
            {
                Name = productDTO.Name,
                Price = productDTO.Price,
                CategoryId = productDTO.CategoryId,
                ImageURL = productDTO.ImageURL
            };
        }
    }
}
