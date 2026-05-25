using System.ComponentModel.DataAnnotations;

public class Book
{
    public int Id { get; set; }
    [Required]
    public string Title { get; set; }= default!;
    [Required]
    public string ISBN { get; set; }= default!;
    [Required]
    public int PublishedYear { get; set; }

    public string Picture { get; set; }= default!;
    [Required]
    public int TotalCopies { get; set; }
    [Required]
    public int AvailableCopies { get; set; }

    // Relationships
    public int AuthorId { get; set; }
    public Author Author { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }
}