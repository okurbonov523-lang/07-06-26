namespace Application.DTOs.BookDTOs;

public class BookBorrowInfoDto
{
    public string MemberName { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}