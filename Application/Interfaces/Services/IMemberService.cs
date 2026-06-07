using Application.DTOs.MemberDTOs;
using Application.Results;
using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IMemberService
{
    Task<Result<IEnumerable<MemberDto>>> GetAllAsync();
    Task<Result<MemberDto>> GetByIdAsync(int id);
    Task<Result<bool>> CreateAsync(CreateMemberDto dto);
    Task<Result<bool>> UpdateAsync(int id, UpdateMemberDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<IEnumerable<TopReaderDto>>> GetTopReadersAsync();
}