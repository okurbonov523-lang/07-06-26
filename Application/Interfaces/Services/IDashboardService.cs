using Application.DTOs.DashboardDTOs;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IDashboardService
{
    Task<Result<DashboardStatisticsDto>> GetStatisticsAsync();
}