namespace Application.DTOs.BookDTOs;

public class UpdateBookDto
{
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public int CategoryId { get; set; }
}