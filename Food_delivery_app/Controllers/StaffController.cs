using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.Models;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffController : ControllerBase
{
    private readonly AppDbContext _context;

    public StaffController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult CreateStaff(User staff)
    {
        staff.Role = "Staff";

        _context.Users.Add(staff);
        _context.SaveChanges();

        return Ok(new { message = "Staff created successfully" });
    }

    [HttpGet]
    public IActionResult GetStaff()
    {
        var staff = _context.Users
            .Where(u => u.Role == "Staff")
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email
            })
            .ToList();

        return Ok(staff);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteStaff(int id)
    {
        var staff = _context.Users.Find(id);

        if (staff == null)
            return NotFound();

        _context.Users.Remove(staff);
        _context.SaveChanges();

        return Ok(new { message = "Staff deleted" });
    }
}