namespace Application.DTOs.BookDTOs;

public class BookDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }
    public string Category { get; set; }
    public List<BookBorrowInfoDto> Borrows { get; set; }
}