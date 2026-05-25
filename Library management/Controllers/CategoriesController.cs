using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // সব ক্যাটাগরির লিস্ট পাওয়ার জন্য
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return Ok(categories);
        }

        // নির্দিষ্ট একটি ক্যাটাগরির ডাটা পাওয়ার জন্য
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound("ক্যাটাগরি পাওয়া যায়নি।");
            return Ok(category);
        }

        // নতুন ক্যাটাগরি যোগ করার জন্য
        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _categoryRepository.AddAsync(category);
            if (await _categoryRepository.SaveAllAsync())
            {
                return Ok(category);
            }
            return BadRequest("ক্যাটাগরি যোগ করতে সমস্যা হয়েছে।");
        }

        // ক্যাটাগরি ডিলিট করার জন্য
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();

            _categoryRepository.Delete(category);
            if (await _categoryRepository.SaveAllAsync())
                return Ok("ক্যাটাগরি সফলভাবে মুছে ফেলা হয়েছে।");

            return BadRequest("মুছে ফেলতে সমস্যা হয়েছে।");
        }
    }
}