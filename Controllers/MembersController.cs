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
    public async Task<ActionResult<Member>> RegisterMember(Member member)
    {
        member.IsActive = true; // Set IsActive to true automatically
        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(RegisterMember), new { id = member.Id }, member);
    }
}