using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EbookApi;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace EbookApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly Store _store;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        Store store,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _store = store;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("signup")]
    public IActionResult Signup(SignupRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email) || request.Password?.Length < 6)
            return BadRequest("Name, email and a password of at least 6 characters are required.");

        lock (_store.Lock)
        {
            if (_store.Users.Any(user => user.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
                return Conflict("Email is already registered.");

            var user = new User { Id = _store.NextUserId(), Name = request.Name, Email = request.Email };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password!);
            _store.Users.Add(user);
            return Created($"/api/users/{user.Id}", new { user.Id, user.Name, user.Email });
        }
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        lock (_store.Lock)
        {
            var user = _store.Users.FirstOrDefault(candidate => candidate.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
            if (user is null || _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                return Unauthorized();

            return Ok(new { token = CreateToken(user), name = user.Name, email = user.Email });
        }
    }

    [HttpPost("forgot-password")]
    public IActionResult ForgotPassword(ForgotPasswordRequest request)
    {
        lock (_store.Lock)
        {
            var user = _store.Users.FirstOrDefault(candidate => candidate.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
            if (user is null)
                return Ok(new { message = "If the email exists, a reset token has been issued." });

            user.ResetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);
            _logger.LogInformation("Password reset token for {Email}: {Token}", user.Email, user.ResetToken);
            return Ok(new { message = "If the email exists, a reset token has been issued.", resetToken = user.ResetToken });
        }
    }

    [HttpPost("reset-password")]
    public IActionResult ResetPassword(ResetPasswordRequest request)
    {
        if (request.NewPassword?.Length < 6)
            return BadRequest("Password must be at least 6 characters.");

        lock (_store.Lock)
        {
            var user = _store.Users.FirstOrDefault(candidate => candidate.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
            if (user is null || user.ResetToken is null || user.ResetToken != request.Token || user.ResetTokenExpiry < DateTime.UtcNow)
                return BadRequest("Invalid or expired reset token.");

            user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword!);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;
            return Ok(new { message = "Password has been reset." });
        }
    }

    private string CreateToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("name", user.Name),
            new Claim("role", user.Role.ToString().ToLowerInvariant()),
        };
        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpiryMinutes"]!)),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)),
                SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}