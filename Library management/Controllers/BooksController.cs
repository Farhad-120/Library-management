using AutoMapper;
using Library_management.DTOs;
using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public BooksController(IBookRepository bookRepository, IFileService fileService, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        // ১. সব বইয়ের লিস্ট দেখা (Author এবং Category সহ)
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _bookRepository.GetBooksWithAuthorsAsync();
            var booksDto = _mapper.Map<IEnumerable<BookReadDto>>(books);
            return Ok(booksDto);
        }

 
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return NotFound("Book not found");

            var bookDto = _mapper.Map<BookReadDto>(book);
            return Ok(bookDto);
        }


        [HttpPost]
     
        public async Task<IActionResult> CreateBook([FromForm] BookCreateDto bookDto)
        {
            var book = _mapper.Map<Book>(bookDto);

            // ছবি হ্যান্ডেল করা
            if (bookDto.ImageFile != null)
            {
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
                book.Picture = await _fileService.SaveFileAsync(bookDto.ImageFile, allowedExtensions);
            }

            await _bookRepository.AddAsync(book);
            var result = await _bookRepository.SaveAllAsync();

            if (result)
            {
                var readDto = _mapper.Map<BookReadDto>(book);
                return CreatedAtAction(nameof(GetBook), new { id = book.Id }, readDto);
            }

            return BadRequest("Failed to create book");
        }

        // ৪. বই ডিলিট করা (সাথেই ছবিও ডিলিট হবে)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return NotFound();

            // সার্ভার থেকে ছবি ডিলিট করা
            if (!string.IsNullOrEmpty(book.Picture))
            {
                _fileService.DeleteFile(book.Picture);
            }

            _bookRepository.Delete(book);
            if (await _bookRepository.SaveAllAsync()) return Ok("Book deleted successfully");

            return BadRequest("Failed to delete book");
        }
    }
}