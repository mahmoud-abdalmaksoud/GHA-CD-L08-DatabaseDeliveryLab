using Microsoft.EntityFrameworkCore;
using TicketFlow.Api.Data;
using TicketFlow.Api.Models;

namespace TicketFlow.Api.Repositories;

public interface IEventRepository
{
    Task<IReadOnlyList<EventCategory>> GetCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<EventItem>> GetEventsAsync(CancellationToken ct = default);
    Task<EventItem> CreateEventAsync(string title, decimal price, int categoryId, CancellationToken ct = default);
    Task<bool> DeleteEventAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken ct = default);
    Task<Order?> CreateOrderAsync(int eventItemId, string customerName, int quantity, CancellationToken ct = default);
}

public class EfEventRepository(TicketFlowDbContext db) : IEventRepository
{
    public async Task<IReadOnlyList<EventCategory>> GetCategoriesAsync(CancellationToken ct = default)
        => await db.EventCategories.AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<EventItem>> GetEventsAsync(CancellationToken ct = default)
        => await db.Events.AsNoTracking().Include(e => e.Category).OrderByDescending(e => e.Id).ToListAsync(ct);

    public async Task<EventItem> CreateEventAsync(string title, decimal price, int categoryId, CancellationToken ct = default)
    {
        var item = new EventItem { Title = title, Price = price, CategoryId = categoryId, CreatedAtUtc = DateTime.UtcNow };
        db.Events.Add(item);
        await db.SaveChangesAsync(ct);
        return item;
    }

    public async Task<bool> DeleteEventAsync(int id, CancellationToken ct = default)
    {
        var item = await db.Events.FindAsync([id], ct);
        if (item is null) return false;
        db.Events.Remove(item);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken ct = default)
        => await db.Orders.AsNoTracking().OrderByDescending(o => o.Id).ToListAsync(ct);

    public async Task<Order?> CreateOrderAsync(int eventItemId, string customerName, int quantity, CancellationToken ct = default)
    {
        var exists = await db.Events.AnyAsync(e => e.Id == eventItemId, ct);
        if (!exists) return null;
        var order = new Order
        {
            EventItemId = eventItemId,
            CustomerName = customerName,
            Quantity = quantity,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return order;
    }
}
