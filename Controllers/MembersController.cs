using LibrayAPI.Data;
using LibrayAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrayAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public MembersController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> RegisterMember(Member member)
    {
        member.IsActive = true; // Set IsActive to true automatically
        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        var memberDto = new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            IsActive = member.IsActive
        };

        return CreatedAtAction(nameof(RegisterMember), new { id = member.Id }, memberDto);
    }
}

