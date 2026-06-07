using Application.DTOs.DashboardDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;

namespace Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IBorrowRepository _borrowRepository;

    public DashboardService(IBookRepository bookRepository, IMemberRepository memberRepository, IBorrowRepository borrowRepository)
    {
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _borrowRepository = borrowRepository;
    }

    public async Task<Result<DashboardStatisticsDto>> GetStatisticsAsync()
    {
        var totalBooks = await _bookRepository.GetTotalCountAsync();
        var totalMembers = await _memberRepository.GetTotalCountAsync();
        var activeBorrows = await _borrowRepository.GetActiveCountAsync();
        var totalRevenue = await _borrowRepository.GetTotalRevenueAsync();

        var dto = new DashboardStatisticsDto
        {
            TotalBooks = totalBooks,
            TotalMembers = totalMembers,
            ActiveBorrows = activeBorrows,
            TotalRevenue = totalRevenue
        };

        return Result<DashboardStatisticsDto>.Success(dto);
    }
}