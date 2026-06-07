namespace Application.DTOs.MemberDTOs;

public class CreateMemberDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public DateTime RegisteredAt { get; set; }
}