using APIproject.Data;
using APIproject.DTOs;
using APIproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIproject.Services;

namespace APIproject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var userExists = await _context.Users.AnyAsync(x => x.Login == dto.Login);

        if (userExists)
        {
            return BadRequest("Пользователь с таким логином уже существует");
        }

        var user = new User
        {
            Login = dto.Login,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return Ok("Пользователь успешно зарегистрирован");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Login == dto.Login);

        if (user == null)
        {
            return Unauthorized("Неверный логин или пароль");
        }

        var passwordIsValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

        if (!passwordIsValid)
        {
            return Unauthorized("Неверный логин или пароль");
        }

        var token = _jwtService.GenerateToken(user);

        return Ok(new
        {
            token = token
        });
    }
}