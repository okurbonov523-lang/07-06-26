using Application.DTOs.MemberDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly ILogger<MemberService> _logger;
    private readonly IBorrowRepository _borrowRepository;

    public MemberService(IMemberRepository memberRepository, ILogger<MemberService> logger,  IBorrowRepository borrowRepository)
    {
        _memberRepository = memberRepository;
        _borrowRepository = borrowRepository;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<MemberDto>>> GetAllAsync()
    {
        var members = await _memberRepository.GetAllAsync();
        var result = members.Select(m => new MemberDto
        {
            Id = m.Id,
            FullName = m.FullName,
            Email = m.Email,
            RegisteredAt = m.RegisteredAt
        }).ToList();

        return Result<IEnumerable<MemberDto>>.Success(result);
    }

    public async Task<Result<MemberDto>> GetByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
        {
            return Result<MemberDto>.Failure($"Member with Id {id} not found", ErrorType.NotFound);
        }

        var dto = new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            RegisteredAt = member.RegisteredAt
        };

        return Result<MemberDto>.Success(dto);
    }

    public async Task<Result<bool>> CreateAsync(CreateMemberDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
        {
            return Result<bool>.Failure("Full name is required", ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return Result<bool>.Failure("Email is required", ErrorType.Validation);
        }
        if (!dto.Email.Contains("@"))
        {
            return Result<bool>.Failure("Invalid email format", ErrorType.Validation);
        }

        var member = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email,
            RegisteredAt = dto.RegisteredAt
        };

        await _memberRepository.AddAsync(member);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateAsync(int id, UpdateMemberDto dto)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
        {
            return Result<bool>.Failure($"Member with Id {id} not found", ErrorType.NotFound);
        }
        
        if (string.IsNullOrWhiteSpace(dto.FullName))
        {
            return Result<bool>.Failure("Full name is required", ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return Result<bool>.Failure("Email is required", ErrorType.Validation);
        }
        
        if (!dto.Email.Contains("@"))
        {
            return Result<bool>.Failure("Invalid email format", ErrorType.Validation);
        }
        
        member.FullName = dto.FullName;
        member.Email = dto.Email;
        member.RegisteredAt = dto.RegisteredAt;

        await _memberRepository.UpdateAsync(member);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
        {
            return Result<bool>.Failure($"Member with Id {id} not found", ErrorType.NotFound);
        }

        await _memberRepository.DeleteAsync(member);
        return Result<bool>.Success(true);
    }
    
    public async Task<Result<IEnumerable<TopReaderDto>>> GetTopReadersAsync()
    {
        var borrows = await _borrowRepository.GetAllAsync();
        var borrowsList = borrows.ToList();

        var topReaders = borrowsList
            .GroupBy(b => b.MemberId)
            .Select(g => new TopReaderDto
            {
                MemberName = g.First().Member?.FullName ?? "Unknown",
                TotalBorrows = g.Count()
            })
            .OrderByDescending(r => r.TotalBorrows)
            .Take(3)
            .ToList();

        return Result<IEnumerable<TopReaderDto>>.Success(topReaders);
    }
}