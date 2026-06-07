
using Application.DTOs.BookDTOs;
using Application.Results;
namespace Application.Interfaces.Services;

public interface IBookService
{
    Task<Result<IEnumerable<BookDto>>> GetAllAsync();
    Task<Result<BookDto?>> GetByIdAsync(int id);
    Task<Result<bool>> CreateAsync(CreateBookDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateBookDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<PagedResult<BookDto>>> GetFilteredAsync(BookFilterDto filter);
    Task<Result<BookStatisticsDto>> GetStatisticsAsync();
    Task<Result<IEnumerable<TopBorrowedBookDto>>> GetTopBorrowedBooksAsync(); 
    Task<Result<BookDetailsDto>> GetBookDetailsAsync(int id);
}