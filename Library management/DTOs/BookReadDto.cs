namespace Library_management.DTOs
{
    public class BookReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string ISBN { get; set; } = default!;
        public int PublishedYear { get; set; }
        public string Picture { get; set; } = default!;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string AuthorName { get; set; } = default!; 
        public string CategoryName { get; set; } = default!;
    }
}