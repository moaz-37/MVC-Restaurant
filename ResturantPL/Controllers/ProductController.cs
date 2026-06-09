using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantPL.ViewModel.Product;
using System.Security.Claims;

namespace ResturantPL.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        public ProductController(ICartService cartService, IProductService productService, ICategoryService categoryService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _cartService = cartService;
            _categoryService = categoryService;
            _webHostEnvironment = webHostEnvironment;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            IEnumerable<ProductDTO> list = await _productService.GetAllWithCategory();
            List<ProductVM> listVM = new List<ProductVM>();
            foreach (var item in list)
            {
                listVM.Add(new ProductVM(item.Id, item.Name, item.Price, item.Category, item.ImageURL));
            }
            return View(listVM);
        }
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Menu()
        {
            IEnumerable<ProductDTO> list = await _productService.GetAllWithCategory();
            List<ProductMenuVM> listVM = new List<ProductMenuVM>();
            foreach (var item in list)
            {
                listVM.Add(new ProductMenuVM(item.Id, item.Name, item.Price, item.Category.Name, item.ImageURL));
            }
            return View(listVM);
        }
        [Authorize(Roles = "User")]
        public async Task<IActionResult> AddToCart(int Id)
        {
            var userId = CurrentUserId;
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("", "User is not authenticated.");
                return Unauthorized();
            }
            CartDTO? cart = await _cartService.GetCartDTO(userId);
            if (cart == null)
            {
                TempData["Error"] = "Cart not found.";
                return RedirectToAction("Menu");
            }
            await _cartService.AddProductToCart(cart.Id, Id, 1);
            TempData["Success"] = "Item added to cart.";
            return RedirectToAction("Menu");
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            IEnumerable<CategoryDTO> categories = await _categoryService.GetAll();
            var vm = new ProductCreateVM(0, "", 0, 0, "", categories, null);
            return View(vm);
        }
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> CreateProduct(ProductCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm = vm with { Categories = await _categoryService.GetAll() };
                return View("Create", vm);
            }
            if (vm.ImageFile != null)
            {
                var fileName = $"{Guid.NewGuid()}-{vm.ImageFile.FileName}";
                var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                    await vm.ImageFile.CopyToAsync(stream);

                vm = vm with { ImageURL = $"/images/{fileName}" };
            }
            await _productService.CreateProduct(new ProductCreateDTO(vm.Name, vm.Price, vm.CategoryId, vm.ImageURL));
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Delete(int Id)
        {
            return View(Id);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteProduct(int Id)
        {
            await _productService.DeleteProduct(Id);
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int Id)
        {
            ProductEditDTO? dto = await _productService.GetProduct(Id);
            IEnumerable<CategoryDTO> categories = await _categoryService.GetAll();
            ProductEditVM product = new ProductEditVM(dto.Id,dto.Name, dto.Price, dto.CategoryId, dto.ImageURL,categories,null);
            return View(product);
        }
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> EditProduct(int Id,ProductEditVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm = vm with { Categories = await _categoryService.GetAll() };
                return View("Edit", vm);
            }
            if (vm.ImageFile != null)
            {
                var fileName = $"{Guid.NewGuid()}-{vm.ImageFile.FileName}";
                var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                    await vm.ImageFile.CopyToAsync(stream);

                vm = vm with { ImageURL = $"/images/{fileName}" };
            }
            ProductEditDTO product = new ProductEditDTO(vm.Id, vm.Name, vm.ImageURL, vm.Price, vm.CategoryId);
            await _productService.UpdateProduct(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
