using Application.DTOs.BookDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowRepository _borrowRepository;
    private readonly ILogger<BookService> _logger;

    public BookService(IBookRepository bookRepository, ILogger<BookService> logger,  IBorrowRepository borrowRepository)
    {
        _bookRepository = bookRepository;
        _logger = logger;
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<IEnumerable<BookDto>>> GetAllAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        var result = await books.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Price = b.Price,
            PublishedYear = b.PublishedYear,
            CategoryId = b.CategoryId,
            CategoryName = b.Category.Name
        }).ToListAsync();

        return Result<IEnumerable<BookDto>>.Success(result);
    }

    public async Task<Result<BookDto?>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting book by Id: {Id}", id);

        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            _logger.LogWarning("Book with Id {Id} not found", id);
            return Result<BookDto?>.Failure($"Book with Id {id} not found", ErrorType.NotFound);
        }

        var dto = new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = book.Category?.Name
        };

        return Result<BookDto?>.Success(dto);
    }

    public async Task<Result<bool>> CreateAsync(CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            _logger.LogWarning("Book title is empty");
            return Result<bool>.Failure("Book title is required", ErrorType.Validation);
        }
        
        if (dto.Price <= 0)
        {
            _logger.LogWarning($"Book price must be greater than 0");
            return Result<bool>.Failure("Price must be greater than 0", ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(dto.Author))
        {
            _logger.LogWarning("Book author is empty");
            return Result<bool>.Failure("Book author is required", ErrorType.Validation);
        }

        if (dto.PublishedYear <= 0 || dto.PublishedYear > DateTime.UtcNow.Year)
        {
            _logger.LogWarning("Invalid published year: {Year}", dto.PublishedYear);
            return Result<bool>.Failure("Invalid published year", ErrorType.Validation);
        }

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Price = dto.Price,
            PublishedYear = dto.PublishedYear,
            CategoryId = dto.CategoryId
        };

        await _bookRepository.AddAsync(book);
        _logger.LogInformation("Book created with Id: {Id}", book.Id);

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            _logger.LogWarning("Book with Id {Id} not found", id);
            return Result<bool>.Failure($"Book with Id {id} not found", ErrorType.NotFound);
        }

        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            _logger.LogWarning("Book title is empty");
            return Result<bool>.Failure("Book title is required", ErrorType.Validation);
        }

        if (dto.Title.Length > 200)
        {
            _logger.LogWarning("Book title too long: {Length}", dto.Title.Length);
            return Result<bool>.Failure("Book title cannot exceed 200 characters", ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(dto.Author))
        {
            _logger.LogWarning("Book author is empty");
            return Result<bool>.Failure("Book author is required", ErrorType.Validation);
        }

        if (dto.Author.Length > 100)
        {
            _logger.LogWarning("Book author too long: {Length}", dto.Author.Length);
            return Result<bool>.Failure("Book author cannot exceed 100 characters", ErrorType.Validation);
        }

        if (dto.PublishedYear <= 0 || dto.PublishedYear > DateTime.UtcNow.Year)
        {
            _logger.LogWarning("Invalid published year: {Year}", dto.PublishedYear);
            return Result<bool>.Failure("Invalid published year", ErrorType.Validation);
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Price = dto.Price;
        book.PublishedYear = dto.PublishedYear;
        book.CategoryId = dto.CategoryId;

        await _bookRepository.UpdateAsync(book);
        _logger.LogInformation("Book with Id {Id} updated", id);

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            _logger.LogWarning("Book with Id {Id} not found", id);
            return Result<bool>.Failure($"Book with Id {id} not found", ErrorType.NotFound);
        }

        await _bookRepository.DeleteAsync(book);
        _logger.LogInformation("Book with Id {Id} deleted", id);

        return Result<bool>.Success(true);
    }

    public async Task<Result<PagedResult<BookDto>>> GetFilteredAsync(BookFilterDto filter)
    {
        var query = await _bookRepository.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query = query.Where(b => b.Title.Contains(filter.SearchTerm) || b.Author.Contains(filter.SearchTerm));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == filter.CategoryId);
        }
        
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(b => b.Price >= filter.MinPrice);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(b => b.Price <= filter.MaxPrice);
        }
        
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                PublishedYear = b.PublishedYear,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name
            }).ToListAsync();

        var pagedresult = new PagedResult<BookDto>(items, totalCount, filter.Page, filter.PageSize);
        return Result<PagedResult<BookDto>>.Success(pagedresult);
    }

    public async Task<Result<BookStatisticsDto>> GetStatisticsAsync()
    {
        var totalBooks = await _bookRepository.GetTotalCountAsync();
        var averagePrice = await _bookRepository.GetAveragePriceAsync();
        var totalBorrows = await _borrowRepository.GetTotalCountAsync();

        var dto = new BookStatisticsDto
        {
            TotalBooks = totalBooks,
            AveragePrice = averagePrice,
            TotalBorrows = totalBorrows
        };
        return Result<BookStatisticsDto>.Success(dto);
    }

        public async Task<Result<IEnumerable<TopBorrowedBookDto>>> GetTopBorrowedBooksAsync()
        {
            var borrows = await _borrowRepository.GetAllAsync();
            var borrowList = await borrows
                .ToListAsync();
            var topBooks = borrowList
                .GroupBy(b => b.BookId)
                .Select(g => new TopBorrowedBookDto
                {
                    BookTitle = g.First().Book.Title,
                    TotalBorrows = g.Count(),
                })
                .OrderByDescending(b => b.TotalBorrows)
                .Take(5)
                .ToList();
            
            return Result<IEnumerable<TopBorrowedBookDto>>.Success(topBooks);
        }
        public async Task<Result<BookDetailsDto>> GetBookDetailsAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                return Result<BookDetailsDto>.Failure($"Book with Id {id} not found", ErrorType.NotFound);

            var borrows = await _borrowRepository.GetByBookIdAsync(id);

            var dto = new BookDetailsDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                PublishedYear = book.PublishedYear,
                Category = book.Category?.Name,
                Borrows = borrows.Select(b => new BookBorrowInfoDto
                {
                    MemberName = b.Member?.FullName,
                    BorrowDate = b.BorrowDate,
                    ReturnDate = b.ReturnDate
                }).ToList()
            };

            return Result<BookDetailsDto>.Success(dto);
        }
}