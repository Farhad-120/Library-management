using Library_management.Models;

namespace Library_management.Interfaces
{
    public interface IBorrowRepository : IGenericRepository<BookBorrow>
    {
        Task<IEnumerable<BookBorrow>> GetUserBorrowHistoryAsync(string userId);
        Task<bool> IsBookAvailableAsync(int bookId);
        // বই ধারের পর সংখ্যা কমানো বা বাড়ানোর জন্য
        Task UpdateBookStockAsync(int bookId, int amount);
    }
}