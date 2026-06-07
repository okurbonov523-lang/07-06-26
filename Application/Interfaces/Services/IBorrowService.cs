using Application.DTOs.BorrowDTOs;
using Application.Results;
using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IBorrowService
{
    Task<Result<IEnumerable<BorrowDto>>> GetAllAsync();
    
    Task<Result<BorrowDto?>> GetByIdAsync(int id);
    
    Task<Result<bool>> CreateAsync(CreateBorrowDto dto);
    
    Task<Result<bool>> UpdateAsync(int id,UpdateBorrowDto dto);
    
    Task<Result<bool>> DeleteAsync(int id);
    
}