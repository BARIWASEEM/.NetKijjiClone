using Microsoft.EntityFrameworkCore;
using TodoCrudApi.DTOs;
using TodoCrudApi.Models;

namespace TodoCrudApi.Data.Services;

public class UserService : IUserService
{
    private readonly ApiContext _db;

    public UserService(ApiContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        return await _db.Users
            .AsNoTracking()
            .Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                IsCompleted = u.IsCompleted
            })
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                IsCompleted = u.IsCompleted
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UserDto> CreateAsync(UserDto dto)
    {
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            IsCompleted = dto.IsCompleted
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        dto.Id = user.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, UserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Email = dto.Email;
        user.IsCompleted = dto.IsCompleted;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }
}