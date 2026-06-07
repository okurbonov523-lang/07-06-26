namespace Application.DTOs.BorrowDTOs;

public class CreateBorrowDto
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}