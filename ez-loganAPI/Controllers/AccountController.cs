using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ez_loganAPI.Data;
using ez_loganAPI.Dtos;
using ez_loganAPI.Models;

namespace ez_loganAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        ApplicationDbContext context,
        IPasswordHasher<User> passwordHasher,
        ILogger<AccountController> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
    {
        // [ApiController] already short-circuits with a 400 ValidationProblem
        // when RegisterRequest's DataAnnotations/IValidatableObject rules fail.

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var alreadyExists = await _context.Users.AnyAsync(u =>
            u.Email == normalizedEmail ||
            (u.DocumentType == request.DocumentType && u.DocumentNumber == request.DocumentNumber));

        if (alreadyExists)
        {
            return Conflict(new { message = "Ya existe un usuario registrado con ese correo o documento." });
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DocumentType = request.DocumentType,
            DocumentNumber = request.DocumentNumber.Trim(),
            Email = normalizedEmail,
            RegisteredAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Conflict while registering user with email {Email}", normalizedEmail);
            return Conflict(new { message = "Ya existe un usuario registrado con ese correo o documento." });
        }

        _logger.LogInformation("User registered: {Email}", user.Email);

        var response = new RegisterResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            DocumentType = user.DocumentType,
            DocumentNumber = user.DocumentNumber,
            Email = user.Email,
            RegisteredAt = user.RegisteredAt
        };

        // TODO: switch to CreatedAtAction once a GET /api/Account/{id} endpoint exists.
        return StatusCode(StatusCodes.Status201Created, response);
    }
}
