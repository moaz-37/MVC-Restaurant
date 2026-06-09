using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantBL.Mapping;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;
namespace ResturantBL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }
        public async Task CreateProduct(ProductCreateDTO productDTO)
        {
            Product product = productDTO.ToEntity();
            await _productRepo.AddAsync(product);
            await _productRepo.SaveAsync();
        }

        public async Task DeleteProduct(int productId)
        {
            Product? product = await _productRepo.GetByIdAsync(productId);
            if (product != null)
            {
                _productRepo.Delete(product);
                await _productRepo.SaveAsync();
            }
        }

        public async Task<IEnumerable<ProductDTO>> GetAll()
        {
            IEnumerable<Product> list = await _productRepo.GetAllAsync();
            List<ProductDTO> productDTOs = new List<ProductDTO>();
            foreach(var item in list)
            {
                productDTOs.Add(item.ToDTO());
            }
            return productDTOs;
        }
        public async Task<IEnumerable<ProductDTO>> GetAllWithCategory()
        {
            IEnumerable<Product> list = await _productRepo.GetAllWithCategoryAsync();
            List<ProductDTO> productDTOs = new List<ProductDTO>();
            foreach(var item in list)
            {
                productDTOs.Add(item.ToDTO());
            }
            return productDTOs;
        }

        public async Task<ProductEditDTO?> GetProduct(int productId)
        {
            Product? product = await _productRepo.GetByIdAsync(productId);
            if(product==null) throw new NullReferenceException(nameof(product));
            ProductEditDTO productDTO = new ProductEditDTO(product.Id, product.Name, product.ImageURL, product.Price, product.CategoryId);
            return productDTO;
        }

        public async Task UpdateProduct(ProductEditDTO productDTO)
        {
            Product product = new Product()
            {
                Id = productDTO.Id,
                Name = productDTO.Name,
                Price = productDTO.Price,
                ImageURL = productDTO.ImageURL,
                CategoryId = productDTO.CategoryId,
            };
            _productRepo.Update(product);
            await _productRepo.SaveAsync();
        }
    }
}
