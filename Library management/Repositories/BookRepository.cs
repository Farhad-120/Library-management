
using Library_management.Interfaces;
using Library_management.Models;
using Microsoft.EntityFrameworkCore;
using YourProjectName.Data;

namespace Library_management.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        // আলাদা করে _context ডিক্লেয়ার করার প্রয়োজন নেই
        public BookRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Book>> GetBooksWithAuthorsAsync()
        {
            // এটি তখনই কাজ করবে যখন GenericRepository তে _context protected থাকবে
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToListAsync();
        }
    }
}