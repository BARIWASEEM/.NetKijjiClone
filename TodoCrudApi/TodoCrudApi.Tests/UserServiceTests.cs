using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoCrudApi.Data;
using TodoCrudApi.Data.Services;

namespace TodoCrudApi.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotExist()
    {  // Arrange: create an isolated, temporary database.
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApiContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new ApiContext(options);
        await db.Database.EnsureCreatedAsync();

        var service = new UserService(db);
         // Act: ask for an ID that isn't in the database.
        var result = await service.GetByIdAsync(123); // Assuming 999 is an ID that doesn't exist.
 // Assert: check the expected behavior.
        Assert.Null(result);
    }
}


