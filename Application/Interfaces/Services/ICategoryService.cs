using Application.DTOs.CategoryDTOs;
using Application.Results;

namespace Application.Interfaces.Services;

public interface ICategoryService
{
    Task<Result<IEnumerable<CategoryDto>>> GetAllAsync(); 
    Task<Result<CategoryDto?>> GetByIdAsync(int id);
    Task<Result<bool>> CreateAsync(CreateCategoryDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}