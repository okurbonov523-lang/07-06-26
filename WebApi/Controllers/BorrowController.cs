using Application.DTOs.BorrowDTOs;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/borrows")]
public class BorrowController : BaseController
{
    private readonly IBorrowService _borrowService;

    public BorrowController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _borrowService.GetAllAsync();
        return HandleError<IEnumerable<BorrowDto>>(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _borrowService.GetByIdAsync(id);
        return HandleError<BorrowDto?>(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBorrowDto dto)
    {
        var result = await _borrowService.CreateAsync(dto);
        return HandleError<bool>(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBorrowDto dto)
    {
        var result = await _borrowService.UpdateAsync(id, dto);
        return HandleError<bool>(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _borrowService.DeleteAsync(id);
        return HandleError<bool>(result);
    }
}