
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourProjectName.Data;

namespace Library_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummary>> GetSummary()
        {
            var summary = new DashboardSummary
            {
                // মোট বইয়ের সংখ্যা
                TotalBooks = await _context.Books.CountAsync(),

                // মোট ইউজারের সংখ্যা (যাদের রোল 'Member')
                TotalMembers = await _context.Users.CountAsync(),

                // বর্তমানে কতগুলো বই ধার দেওয়া আছে (ReturnDate এখনো খালি)
                CurrentlyBorrowed = await _context.BookBorrows
                    .CountAsync(b => b.ReturnDate == null),

                // কতগুলো বইয়ের ফেরত দেওয়ার সময় পার হয়ে গেছে
                OverdueBooks = await _context.BookBorrows
                    .CountAsync(b => b.ReturnDate == null && b.DueDate < DateTime.Now),

                // মোট কত টাকা জরিমানা আদায় হয়েছে
                TotalPenaltyCollected = await _context.Penalties
                    .Where(p => p.IsPaid)
                    .SumAsync(p => p.Amount)
            };

            return Ok(summary);
        }
    }
}