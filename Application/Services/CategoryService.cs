using Application.DTOs.CategoryDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        var result = await categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        }).ToListAsync();

        return Result<IEnumerable<CategoryDto>>.Success(result);
    }

    public async Task<Result<CategoryDto?>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting category by Id: {Id}", id);

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            _logger.LogWarning("Category with Id {Id} not found", id);
            return Result<CategoryDto?>.Failure($"Category with Id {id} not found", ErrorType.NotFound);
        }

        var dto = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

        return Result<CategoryDto?>.Success(dto);
    }

    public async Task<Result<bool>> CreateAsync(CreateCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            _logger.LogWarning("Category name is empty");
            return Result<bool>.Failure("Category name is required", ErrorType.Validation);
        }

        if (dto.Name.Length > 100)
        {
            _logger.LogWarning("Category name too long");
            return Result<bool>.Failure("Category name cannot exceed 100 characters", ErrorType.Validation);
        }

        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _categoryRepository.AddAsync(category);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            _logger.LogWarning("Category with Id {Id} not found", id);
            return Result<bool>.Failure($"Category with Id {id} not found", ErrorType.NotFound);
        }

        category.Name = dto.Name;
        category.Description = dto.Description;

        await _categoryRepository.UpdateAsync(category);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            _logger.LogWarning("Category with Id {Id} not found", id);
            return Result<bool>.Failure($"Category with Id {id} not found", ErrorType.NotFound);
        }

        await _categoryRepository.DeleteAsync(category);
        return Result<bool>.Success(true);
    }
}