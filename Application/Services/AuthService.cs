using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.DTOs.AuthDto;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IMemberRepository memberRepository, IConfiguration configuration)
    {
        _memberRepository = memberRepository;
        _configuration = configuration;
    }

    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto registerDto)
    {
        var existingMember = await _memberRepository.GetByEmailAsync(registerDto.Email);
        if (existingMember != null)
            return Result<AuthResponseDto>.Failure("User with this email already exists", ErrorType.Conflict);

        var member = new Member
        {
            FullName = registerDto.FullName,
            Email = registerDto.Email,
            PasswordHash = HashPassword(registerDto.Password),
            RegisteredAt = DateTime.UtcNow
        };

        await _memberRepository.AddAsync(member);
    
        var token = GenerateToken(member);
        return Result<AuthResponseDto>.Success(token);
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto loginDto)
    {
        var member = await _memberRepository.GetByEmailAsync(loginDto.Email);
        if (member == null)
            return Result<AuthResponseDto>.Failure("Invalid email or password", ErrorType.Unauthorized);

        if (!VerifyPassword(loginDto.Password, member.PasswordHash))
            return Result<AuthResponseDto>.Failure("Invalid email or password", ErrorType.Unauthorized);

        var token = GenerateToken(member);
        return Result<AuthResponseDto>.Success(token);
    }

    private AuthResponseDto GenerateToken(Member member)
    {
        var secret = _configuration["JwtSettings:Secret"];      // ← _configuration
        var issuer = _configuration["JwtSettings:Issuer"];
        var audience = _configuration["JwtSettings:Audience"];
        var expiryMinutes = int.Parse(_configuration["JwtSettings:ExpiryMinutes"]);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()),
            new Claim(ClaimTypes.Email, member.Email),
            new Claim(ClaimTypes.Name, member.FullName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: creds
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = member.Email,
            FullName = member.FullName,
            ExpiresAt = token.ValidTo
        };
    }
}