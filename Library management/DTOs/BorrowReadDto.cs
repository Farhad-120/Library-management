public class BorrowReadDto
{
    public int Id { get; set; }
    public string BookTitle { get; set; } = default!;
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
}