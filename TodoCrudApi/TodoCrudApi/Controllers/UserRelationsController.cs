using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoCrudApi.Data;
using TodoCrudApi.Models;

namespace TodoCrudApi.Controllers;

[Route("api/users/{userId:int}")]
[ApiController]
public class UserRelationsController : ControllerBase
{
    private readonly ApiContext _db;

    public UserRelationsController(ApiContext db)
    {
        _db = db;
    }

    // GET api/users/1/full -> Returns user + 1:1 profile + 1:N tasks + M:N roles
    [HttpGet("full")]
    public async Task<IActionResult> GetFullUser(int userId)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Include(u => u.Profile)
            .Include(u => u.Tasks)
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == userId);

        return user is null ? NotFound() : Ok(user);
    }

    // 1:1 -> PUT api/users/1/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpsertProfile(int userId, UserProfile input)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId))
            return NotFound("User not found.");

        var existing = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (existing is null)
        {
            input.Id = 0;
            input.UserId = userId;
            _db.UserProfiles.Add(input);
            await _db.SaveChangesAsync();
            return Ok(input);
        }

        existing.Bio = input.Bio;
        existing.PhoneNumber = input.PhoneNumber;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    // 1:N -> POST api/users/1/tasks
    [HttpPost("tasks")]
    public async Task<IActionResult> AddTask(int userId, UserTask task)
    {
        if (!await _db.Users.AnyAsync(u => u.Id == userId))
            return NotFound("User not found.");

        task.Id = 0;
        task.UserId = userId;
        _db.UserTasks.Add(task);
        await _db.SaveChangesAsync();
        return Ok(task);
    }

    // M:N -> POST api/users/1/roles/1
    [HttpPost("roles/{roleId:int}")]
    public async Task<IActionResult> AssignRole(int userId, int roleId)
    {
        var user = await _db.Users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == userId);
        var role = await _db.Roles.FindAsync(roleId);

        if (user is null || role is null)
            return NotFound("User or Role not found.");

        if (!user.Roles.Any(r => r.Id == roleId))
        {
            user.Roles.Add(role);
            await _db.SaveChangesAsync();
        }

        return Ok(user.Roles);
    }
}