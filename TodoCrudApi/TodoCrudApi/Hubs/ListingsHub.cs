using Microsoft.AspNetCore.SignalR;

namespace TodoCrudApi.Hubs;

public class ListingsHub : Hub
{
    public Task JoinListingRoom(int listingId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, $"listing-{listingId}");

    public Task LeaveListingRoom(int listingId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, $"listing-{listingId}");
}
