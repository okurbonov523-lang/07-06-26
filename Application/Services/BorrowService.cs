using Application.DTOs.BorrowDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BorrowService : IBorrowService
{
    private readonly IBorrowRepository _borrowRepository;
    private readonly ILogger<BorrowService> _logger;
    

    public BorrowService(IBorrowRepository borrowRepository, ILogger<BorrowService> logger)
    {
        _borrowRepository = borrowRepository;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<BorrowDto>>> GetAllAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();
        var result = await borrows.Select(b => new BorrowDto
        {
            Id = b.Id,
            BookId = b.BookId,
            MemberId = b.MemberId,
            BorrowDate = b.BorrowDate,
            ReturnDate = b.ReturnDate
        }).ToListAsync();

        return Result<IEnumerable<BorrowDto>>.Success(result);
    }

    public async Task<Result<BorrowDto?>> GetByIdAsync(int id)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);
        if (borrow == null)
        {
            return Result<BorrowDto?>.Failure($"Borrow with Id {id} not found", ErrorType.NotFound);
        }

        var dto = new BorrowDto
        {
            Id = borrow.Id,
            BookId = borrow.BookId,
            MemberId = borrow.MemberId,
            BorrowDate = borrow.BorrowDate,
            ReturnDate = borrow.ReturnDate
        };

        return Result<BorrowDto?>.Success(dto);
    }

    public async Task<Result<bool>> CreateAsync(CreateBorrowDto dto)
    {
        if (dto.BorrowDate == default)
        {
            return Result<bool>.Failure("Borrow date is required", ErrorType.Validation);
        }
        
        if (dto.BorrowDate > DateTime.UtcNow)
        {
            return Result<bool>.Failure("Borrow date cannot be in the future", ErrorType.Validation);
        }
        var bookExists = await _borrowRepository.BookExistsAsync(dto.BookId);
        if (!bookExists)
        {
            return Result<bool>.Failure($"Book with Id {dto.BookId} does not exist", ErrorType.Validation);
        }
        
        var memberExists = await _borrowRepository.MemberExistsAsync(dto.MemberId);
        if (!memberExists)
        {
            return Result<bool>.Failure($"Member with Id {dto.MemberId} does not exist", ErrorType.Validation);
        }

        var borrow = new Borrow
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowDate = dto.BorrowDate,
            ReturnDate = dto.ReturnDate
        };

        await _borrowRepository.AddAsync(borrow);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateAsync(int id,UpdateBorrowDto dto)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);
        if (borrow == null)
        {
            return Result<bool>.Failure($"Borrow with Id {id} not found", ErrorType.NotFound);
        }

        borrow.BookId = dto.BookId;
        borrow.MemberId = dto.MemberId;
        borrow.BorrowDate = dto.BorrowDate;
        borrow.ReturnDate = dto.ReturnDate;

        await _borrowRepository.UpdateAsync(borrow);
        return Result<bool>.Success(true);
    }
    

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var borrow = await _borrowRepository.GetByIdAsync(id);
        if (borrow == null)
        {
            return Result<bool>.Failure($"Borrow with Id {id} not found", ErrorType.NotFound);
        }

        await _borrowRepository.DeleteAsync(borrow);
        return Result<bool>.Success(true);
    }
}