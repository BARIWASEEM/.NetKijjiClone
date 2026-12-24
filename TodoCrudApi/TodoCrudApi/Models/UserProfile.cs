using System.Text.Json.Serialization;

namespace TodoCrudApi.Models;

public class UserProfile
{
    public int Id { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // Foreign key pointing to User.Id
    public int UserId { get; set; }

    // [JsonIgnore] stops User -> Profile -> User -> Profile loops in JSON
    [JsonIgnore]
    public User? User { get; set; }
}

public class UserTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }

    // Foreign key pointing to User.Id
    public int UserId { get; set; }

    [JsonIgnore]
    public User? User { get; set; }
}

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<User> Users { get; set; } = new List<User>();
}