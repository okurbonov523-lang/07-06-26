using Application.DTOs.BookDTOs;
using Application.Interfaces.Services;
using Application.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/books")]
public class BookController : BaseController
{
    private readonly IBookService _bookService;
    private readonly ILogger<BookController> _logger;

    public BookController(IBookService bookService, ILogger<BookController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _bookService.GetAllAsync();
        return HandleError(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _bookService.GetByIdAsync(id);
        return HandleError(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        var result = await _bookService.CreateAsync(dto);
        return HandleError(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBookDto dto)
    {
        var result = await _bookService.UpdateAsync(id, dto);
        return HandleError(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookService.DeleteAsync(id);
        return HandleError(result);
    }
    
    [HttpGet("filter")]
    public async Task<IActionResult> GetFiltered([FromQuery] BookFilterDto filter)
    {
        var result = await _bookService.GetFilteredAsync(filter);
        return HandleError(result);
    }
    
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await _bookService.GetStatisticsAsync();
        return HandleError(result);
    }
    
    [HttpGet("top-borrowed")]
    public async Task<IActionResult> GetTopBorrowed()
    {
        var result = await _bookService.GetTopBorrowedBooksAsync();
        return HandleError(result);
    }
    
    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var result = await _bookService.GetBookDetailsAsync(id);
        return HandleError(result);
    }
}