using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorsController(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            var authors = await _authorRepository.GetAllAsync();
            return Ok(authors);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthor(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return NotFound("লেখক পাওয়া যায়নি।");
            return Ok(author);
        }

  
        [HttpPost]
        public async Task<IActionResult> CreateAuthor(Author author)
        {
            await _authorRepository.AddAsync(author);
            if (await _authorRepository.SaveAllAsync())
            {
                return Ok(author);
            }
            return BadRequest("লেখক যোগ করতে সমস্যা হয়েছে।");
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return NotFound();

            _authorRepository.Delete(author);
            if (await _authorRepository.SaveAllAsync()) return Ok("লেখক সফলভাবে মুছে ফেলা হয়েছে।");

            return BadRequest("মুছে ফেলতে সমস্যা হয়েছে।");
        }
    }
}