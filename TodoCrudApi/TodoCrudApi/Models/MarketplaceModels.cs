using System.Text.Json.Serialization;

namespace TodoCrudApi.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}




public class Location
{
    public int Id { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}






public class Listing
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Condition { get; set; } = "Used - Good";
    //public string Location { get; set; } = "Toronto, ON";
    public string Status { get; set; } = "Active"; // Active | Sold
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public int CategoryId { get; set; }
    public int LocationId { get; set; }
    public Category? Category { get; set; }

     public Location? Location { get; set; }

    public int SellerId { get; set; }
    public User? Seller { get; set; }

    [JsonIgnore]
    public ICollection<ListingMessage> Messages { get; set; } = new List<ListingMessage>();
}

public class ListingMessage
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public int SenderId { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public Listing? Listing { get; set; }
}
