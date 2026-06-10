using Application.DTOs.MemberDTOs;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[Authorize]
[ApiController]
[Route("api/members")]
public class MemberController : BaseController
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _memberService.GetAllAsync();
        return HandleError<IEnumerable<MemberDto>>(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _memberService.GetByIdAsync(id);
        return HandleError<MemberDto>(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberDto dto)
    {
        var result = await _memberService.CreateAsync(dto);
        return HandleError<bool>(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateMemberDto dto)
    {
        var result = await _memberService.UpdateAsync(id, dto);
        return HandleError<bool>(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _memberService.DeleteAsync(id);
        return HandleError<bool>(result);
    }
    [HttpGet("top-readers")]
    public async Task<IActionResult> GetTopReaders()
    {
        var result = await _memberService.GetTopReadersAsync();
        return HandleError(result);
    }
}