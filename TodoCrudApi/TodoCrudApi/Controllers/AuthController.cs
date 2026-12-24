using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoCrudApi.Data;
using TodoCrudApi.Models;

namespace TodoCrudApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ApiContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthController(ApiContext db)
    {
        _db = db;
    }

    public record RegisterRequest(string FirstName, string LastName, string Email, string Password);
    public record LoginRequest(string Email, string Password);
    public record ForgotPasswordRequest(string Email);
    public record ResetPasswordRequest(string Email, string Token, string NewPassword);

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { message = "Email and password are required." });

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == email))
            return BadRequest(new { message = "Email is already registered." });

        var user = new User
        {
            FirstName = req.FirstName.Trim(),
            LastName = req.LastName.Trim(),
            Email = email,
            IsCompleted = false
        };

        user.PasswordHash = _hasher.HashPassword(user, req.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Registration successful.", userId = user.Id, email = user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user is null || string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrEmpty(user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        PasswordVerificationResult result;
        try
        {
            result = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        }
        catch (FormatException)
        {
            return Unauthorized(new { message = "Password hash is invalid. Please use Forgot Password to reset it." });
        }

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid email or password." });

        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user.Id}:{user.Email}"));

        return Ok(new
        {
            message = "Login successful.",
            token,
            user = new { user.Id, user.FirstName, user.LastName, user.Email }
        });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user is null)
            return Ok(new { message = "If that email is registered, a reset token has been generated." });

        user.ResetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Reset token generated (valid for 15 minutes).",
            resetToken = user.ResetToken
        });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user is null ||
            string.IsNullOrWhiteSpace(user.ResetToken) ||
            user.ResetToken != req.Token.Trim() ||
            user.ResetTokenExpiry is null ||
            user.ResetTokenExpiry < DateTime.UtcNow)
        {
            return BadRequest(new { message = "Invalid or expired reset token." });
        }

        if (string.IsNullOrWhiteSpace(req.NewPassword))
            return BadRequest(new { message = "New password is required." });

        user.PasswordHash = _hasher.HashPassword(user, req.NewPassword);
        user.ResetToken = null;
        user.ResetTokenExpiry = null;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Password reset successful. You can now log in." });
    }
}
