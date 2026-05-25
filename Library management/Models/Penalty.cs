public class Penalty
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }

    public int BookBorrowId { get; set; }
    public BookBorrow BookBorrow { get; set; }
}