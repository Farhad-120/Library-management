using Library_management.Models;

public class BookBorrow
{
    public int Id { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } // e.g., Borrowed, Returned, Overdue

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; }
}