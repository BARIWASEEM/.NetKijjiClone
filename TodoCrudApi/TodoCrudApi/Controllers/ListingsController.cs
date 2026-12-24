using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TodoCrudApi.Data;
using TodoCrudApi.Hubs;
using TodoCrudApi.Models;

namespace TodoCrudApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ListingsController : ControllerBase
{
    private readonly ApiContext _db;
    private readonly IHubContext<ListingsHub> _hub;

    public ListingsController(ApiContext db, IHubContext<ListingsHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    public record CreateListingRequest(
        string Title,
        string Description,
        decimal Price,
        string Condition,
        int LocationId,
        int CategoryId,
        int SellerId
    );

    public record SendMessageRequest(int SenderId, string Body);

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() =>
        Ok(await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync());




    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations() =>
        Ok(await _db.Locations.AsNoTracking().OrderBy(c => c.LocationName).ToListAsync());


    [HttpGet]
    public async Task<IActionResult> GetListings(
        [FromQuery] string? q,
        [FromQuery] int? categoryId,
         [FromQuery] int? locationId,
        [FromQuery] decimal? maxPrice)
    {
        var query = _db.Listings
            .AsNoTracking()
            .Include(l => l.Category)
             .Include(l => l.Location)
            .Include(l => l.Seller)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(l =>
                l.Title.ToLower().Contains(term) ||
                l.Description.ToLower().Contains(term));// ||



               // l.Location.ToLower().Contains(term));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
            query = query.Where(l => l.CategoryId == categoryId.Value);

     if (locationId.HasValue && locationId.Value > 0)
            query = query.Where(l => l.LocationId == locationId.Value);


        if (maxPrice.HasValue && maxPrice.Value > 0)
            query = query.Where(l => l.Price <= maxPrice.Value);

        var items = await query
            .OrderByDescending(l => l.CreatedAtUtc)
            .Select(l => new
            {
                l.Id,
                l.Title,
                l.Description,
                l.Price,
                l.Condition,
               // l.Location,
                l.Status,
                l.CreatedAtUtc,
                CategoryName = l.Category != null ? l.Category.Name : "",
                LocationName = l.Location != null ? l.Location.LocationName : "",
                SellerName = l.Seller != null ? $"{l.Seller.FirstName} {l.Seller.LastName}".Trim() : "User",
                l.SellerId
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateListingRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || req.Price < 0)
            return BadRequest(new { message = "Title and valid price are required." });

        var listing = new Listing
        {
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            Price = req.Price,
            Condition = string.IsNullOrWhiteSpace(req.Condition) ? "Used - Good" : req.Condition.Trim(),
           // Location = string.IsNullOrWhiteSpace(req.Location) ? "Toronto, ON" : req.Location.Trim(),
           LocationId = req.LocationId,
            CategoryId = req.CategoryId,
            SellerId = req.SellerId,
            Status = "Active"
        };

        _db.Listings.Add(listing);
        await _db.SaveChangesAsync();

        var created = await _db.Listings
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Include(l => l.Seller)
            .Where(l => l.Id == listing.Id)
            .Select(l => new
            {
                l.Id,
                l.Title,
                l.Description,
                l.Price,
                l.Condition,
               // l.Location,
                l.Status,
                l.CreatedAtUtc,
                CategoryName = l.Category != null ? l.Category.Name : "",
                LocationName = l.Location != null ? l.Location.LocationName : "",
                SellerName = l.Seller != null ? $"{l.Seller.FirstName} {l.Seller.LastName}".Trim() : "User",
                l.SellerId
            })
            .FirstAsync();

        await _hub.Clients.All.SendAsync("ListingCreated", created);
        return Ok(created);
    }

    [HttpPatch("{id:int}/sold")]
    public async Task<IActionResult> MarkSold(int id)
    {
        var listing = await _db.Listings.FindAsync(id);
        if (listing is null) return NotFound();

        listing.Status = "Sold";
        await _db.SaveChangesAsync();

        await _hub.Clients.All.SendAsync("ListingUpdated", new { id = listing.Id, status = listing.Status });
        return Ok(new { id = listing.Id, status = listing.Status });
    }

    [HttpGet("{id:int}/messages")]
    public async Task<IActionResult> GetMessages(int id)
    {
        var messages = await _db.ListingMessages
            .AsNoTracking()
            .Where(m => m.ListingId == id)
            .OrderBy(m => m.SentAtUtc)
            .ToListAsync();
        return Ok(messages);
    }

    [HttpPost("{id:int}/messages")]
    public async Task<IActionResult> SendMessage(int id, SendMessageRequest req)
    {
        if (!await _db.Listings.AnyAsync(l => l.Id == id))
            return NotFound(new { message = "Listing not found." });

        var msg = new ListingMessage
        {
            ListingId = id,
            SenderId = req.SenderId,
            Body = req.Body.Trim()
        };

        _db.ListingMessages.Add(msg);
        await _db.SaveChangesAsync();

        await _hub.Clients.Group($"listing-{id}").SendAsync("MessageReceived", msg);
        return Ok(msg);
    }
}
