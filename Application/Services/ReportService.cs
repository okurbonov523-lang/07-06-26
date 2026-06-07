using Application.DTOs.ReportsDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;

public class ReportService : IReportService
{
    private readonly IBorrowRepository _borrowRepository;

    public ReportService(IBorrowRepository borrowRepository)
    {
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<IEnumerable<MonthlyBorrowsDto>>> GetMonthlyBorrowsAsync()
    {
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
        var borrows = await _borrowRepository.GetBorrowsAfterDateAsync(sixMonthsAgo);

        var result = borrows
            .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
            .Select(g => new MonthlyBorrowsDto
            {
                Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                Count = g.Count()
            })
            .OrderBy(m => m.Month)
            .ToList();

        return Result<IEnumerable<MonthlyBorrowsDto>>.Success(result);
    }
}