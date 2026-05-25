using AutoMapper;
using Library_management.DTOs;
using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IMapper _mapper;

        public BorrowController(IBorrowRepository borrowRepository, IMapper mapper)
        {
            _borrowRepository = borrowRepository;
            _mapper = mapper;
        }

        // ১. নতুন বই ধার দেওয়া
        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBook(BorrowCreateDto borrowDto)
        {
            // বই কি স্টকে আছে?
            var isAvailable = await _borrowRepository.IsBookAvailableAsync(borrowDto.BookId);
            if (!isAvailable) return BadRequest("বইটি বর্তমানে স্টকে নেই।");

            var borrowRecord = new BookBorrow
            {
                BookId = borrowDto.BookId,
                UserId = borrowDto.UserId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(borrowDto.BorrowDays),
                Status = "Borrowed"
            };

            await _borrowRepository.AddAsync(borrowRecord);

            // বইয়ের স্টক ১টি কমানো
            await _borrowRepository.UpdateBookStockAsync(borrowDto.BookId, -1);

            if (await _borrowRepository.SaveAllAsync())
                return Ok("বইটি সফলভাবে ধার দেওয়া হয়েছে।");

            return BadRequest("বই ধার দিতে সমস্যা হয়েছে।");
        }

        // ২. বই ফেরত দেওয়া
        [HttpPost("return/{id}")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var borrowRecord = await _borrowRepository.GetByIdAsync(id);
            if (borrowRecord == null || borrowRecord.ReturnDate != null)
                return BadRequest("ভুল রেকর্ড বা বইটি ইতিমধ্যে ফেরত দেওয়া হয়েছে।");

            borrowRecord.ReturnDate = DateTime.Now;
            borrowRecord.Status = "Returned";

            // বইয়ের স্টক ১টি বাড়িয়ে দেওয়া
            await _borrowRepository.UpdateBookStockAsync(borrowRecord.BookId, 1);

            if (await _borrowRepository.SaveAllAsync())
                return Ok("বইটি সফলভাবে ফেরত নেওয়া হয়েছে।");

            return BadRequest("বই ফেরত নিতে সমস্যা হয়েছে।");
        }

        // ৩. ইউজারের ধারের ইতিহাস দেখা
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetHistory(string userId)
        {
            var history = await _borrowRepository.GetUserBorrowHistoryAsync(userId);
            var historyDto = _mapper.Map<IEnumerable<BorrowReadDto>>(history);
            return Ok(historyDto);
        }
    }
}