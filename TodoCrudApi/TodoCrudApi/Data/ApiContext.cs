using Microsoft.EntityFrameworkCore;
using TodoCrudApi.Models;

namespace TodoCrudApi.Data;

public class ApiContext : DbContext
{
    public ApiContext(DbContextOptions<ApiContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserTask> UserTasks => Set<UserTask>();
    public DbSet<Role> Roles => Set<Role>();



    public DbSet<Category> Categories => Set<Category>();


 public DbSet<Location> Locations => Set<Location>();

    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingMessage> ListingMessages => Set<ListingMessage>();






    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1:1 — User <-> UserProfile
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 1:N — User -> UserTask
        modelBuilder.Entity<User>()
            .HasMany(u => u.Tasks)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // M:N — User <-> Role (creates a "UserRoles" bridge table)
        modelBuilder.Entity<User>()
            .HasMany(u => u.Roles)
            .WithMany(r => r.Users)
            .UsingEntity(j => j.ToTable("UserRoles"));

        // Starter roles so you can test M:N right away
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "Member" }
        );



modelBuilder.Entity<Listing>()
    .HasOne(l => l.Seller)
    .WithMany()
    .HasForeignKey(l => l.SellerId)
    .OnDelete(DeleteBehavior.Cascade);

modelBuilder.Entity<Listing>()
    .HasOne(l => l.Category)
    .WithMany(c => c.Listings)
    .HasForeignKey(l => l.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);


modelBuilder.Entity<Listing>()
    .HasOne(l => l.Location)
   
    .WithMany(c => c.Listings)
    .HasForeignKey(l => l.LocationId)
    .OnDelete(DeleteBehavior.Restrict);






modelBuilder.Entity<ListingMessage>()
    .HasOne<Listing>()
    .WithMany(l => l.Messages)
    .HasForeignKey(m => m.ListingId)
    .OnDelete(DeleteBehavior.Cascade);

modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Electronics", Slug = "electronics" },
    new Category { Id = 2, Name = "Furniture", Slug = "furniture" },
    new Category { Id = 3, Name = "Cars & Vehicles", Slug = "cars-vehicles" },
    new Category { Id = 4, Name = "Services", Slug = "services" });


  modelBuilder.Entity<Location>().HasData(
    new Location { Id = 1, LocationName = "Toronto, ON", Slug = "Toronto, ON" },
    new Location { Id = 2, LocationName = "Scarbrough, ON", Slug = "Scarbrough, ON" },
    new Location { Id = 3, LocationName = "Montreal, QC", Slug = "Montreal, QC" },
    new Location { Id = 4, LocationName = "Shanghai, CN", Slug = "Shanghai, CN" });

    }






}