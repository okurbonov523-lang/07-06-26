using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/reports")]
public class ReportController : BaseController
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("monthly-borrows")]
    public async Task<IActionResult> GetMonthlyBorrows()
    {
        var result = await _reportService.GetMonthlyBorrowsAsync();
        return HandleError(result);
    }
}