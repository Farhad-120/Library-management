public class BorrowCreateDto
{
    public int BookId { get; set; }
    public string UserId { get; set; } = default!;
    public int BorrowDays { get; set; } = 7; // ডিফল্ট ৭ দিনের জন্য
}