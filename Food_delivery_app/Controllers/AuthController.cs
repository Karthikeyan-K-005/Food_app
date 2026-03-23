using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("signup")]
    public IActionResult Signup(SignupDto signup)
    {
        var res=_context.Users.FirstOrDefault(u=> u.Email==signup.Email);
        if(res!=null)
        return BadRequest("Email already exist");
        var obj=new User
        {
            Name=signup.Name,
            Email=signup.Email,
            Password=signup.Password,
            Role="Customer"
        };
        _context.Users.Add(obj);
        _context.SaveChanges();
        return NoContent();
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password);

        if (user == null)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        return Ok(new
        {
            userId = user.Id,
            name = user.Name,
            role = user.Role
        });
    }
}