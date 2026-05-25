
using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.EntityFrameworkCore;
using YourProjectName.Data;

namespace Library_management.Repositories
{
    public class BorrowRepository : GenericRepository<BookBorrow>, IBorrowRepository
    {
        // প্যারেন্ট ক্লাসের (GenericRepository) _context ব্যবহার করছি
        public BorrowRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<BookBorrow>> GetUserBorrowHistoryAsync(string userId)
        {
            return await _context.BookBorrows
                .Include(b => b.Book)
                .Where(u => u.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> IsBookAvailableAsync(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            return book != null && book.AvailableCopies > 0;
        }

        public async Task UpdateBookStockAsync(int bookId, int amount)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book != null)
            {
                book.AvailableCopies += amount; // amount হতে পারে -1 (ধার নেওয়া) বা +1 (ফেরত দেওয়া)
                _context.Books.Update(book);
            }
        }
    }
}