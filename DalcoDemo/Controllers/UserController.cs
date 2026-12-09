using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DalcoDemo.Models;
using DalcoDemo.Dtos;
using DalcoDemo.Data;
using DalcoDemo.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace DalcoDemo.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase //inherit Base Controller
{
    //inherit db context
    private readonly AppDbContext _db;
    private readonly AuthService _authService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserController(AppDbContext db, AuthService authService, IPasswordHasher<User> passwordHasher)
    {
        _db = db;
        _authService = authService;
        _passwordHasher = passwordHasher;
    }
        

    [HttpPost("login")] 
    public async Task<ActionResult<string>> Login(UserLoginDto user)
    {
        var existingUser = await _db.Users
            .FirstOrDefaultAsync(u =>
                u.Username == user.UsernameOrEmail ||
                u.Email == user.UsernameOrEmail);

        if (existingUser == null)
            return Unauthorized("Invalid username/email or password.");

        var passwordCheck = _passwordHasher.VerifyHashedPassword(existingUser, existingUser.HashedPass, user.Password);
        
        if (passwordCheck == PasswordVerificationResult.Success)
        {
            var token = _authService.CreateToken(existingUser);
            return Ok(token);
        }

        return Unauthorized("Invalid Credentials");
    }
    
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserRegisterDto user)
    {
        if (!user.IsValid)
            return BadRequest("Please provide valid credentials.");

        var newUser = new User
        {
            Username = user.Username,
            Email = user.Email,
            HashedPass = user.Password,
            Role = "User",
        };
        
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Username.Trim() == user.Username.Trim());

        if (existingUser != null)
        {
            return Conflict("Username already exists");
        }
    
        newUser.HashedPass = _passwordHasher.HashPassword(newUser, newUser.HashedPass);
        
        _db.Users.Add(newUser);
        await _db.SaveChangesAsync();

        return Ok(newUser);
    }

    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _db.Users.FindAsync(userId);
        if (user is null)
        {
            return NotFound();
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return NoContent();
    }
    
    //Authentication testing
    [Authorize]
    [HttpGet]
    public IActionResult Authenticated()
    {
        return Ok("Authenticated");
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnly()
    {
        return Ok("You are an authenticated admin");
    }
}