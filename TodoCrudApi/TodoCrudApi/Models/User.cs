using System.Text.Json.Serialization;

namespace TodoCrudApi.Models;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }



 // Password & reset fields
    public string PasswordHash { get; set; } = string.Empty;
    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpiry { get; set; }










    // 1:1 -> One user has one profile
    public UserProfile? Profile { get; set; }

    // 1:N -> One user has many tasks
    public ICollection<UserTask> Tasks { get; set; } = new List<UserTask>();

    // M:N -> Many users have many roles
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}