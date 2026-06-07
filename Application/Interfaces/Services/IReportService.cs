using Application.DTOs.ReportsDTOs;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IReportService
{
    Task<Result<IEnumerable<MonthlyBorrowsDto>>> GetMonthlyBorrowsAsync();
}