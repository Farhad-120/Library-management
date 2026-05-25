namespace Library_management.DTOs
{
    public class BookCreateDto
    {
        public string Title { get; set; } = default!;
        public string ISBN { get; set; } = default!;
        public int PublishedYear { get; set; }
        public IFormFile? ImageFile { get; set; } 
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }
}