using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantPL.ViewModel.Category;
namespace ResturantPL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryDTO> categoryDTOs = await _categoryService.GetAll();
            List<CategoryVM> categoryVMs = new List<CategoryVM>();
            foreach (CategoryDTO categoryDTO in categoryDTOs)
            {
                categoryVMs.Add(new CategoryVM(categoryDTO.Id,categoryDTO.Name));
            }
            return View(categoryVMs);
        }
        public async Task<IActionResult> Create()
        {
            var vm = new CategoryCreateVM("");
            return View(vm);
        }
        public async Task<IActionResult> CreateCategory(CategoryCreateVM vm)
        {
           
            await _categoryService.CreateCategory(new CategoryCreateDTO(vm.Name));
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int Id)
        {
            return View(Id);
        }
        public async Task<IActionResult> DeleteCategory(int Id)
        {
            await _categoryService.DeleteCategory(Id);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int Id)
        {
            CategoryDTO dto = await _categoryService.GetById(Id);
            CategoryVM category= new CategoryVM(dto.Id, dto.Name);
            return View(category);
        }
        public async Task<IActionResult> EditCategory(int Id, CategoryVM vm)
        {
            CategoryDTO category = new CategoryDTO(vm.Id, vm.Name);
            await _categoryService.UpdateCategory(category);
            return RedirectToAction(nameof(Index));
        }
    }
}
