using TicketFlow.Api.Models;
using TicketFlow.Api.Repositories;
using Xunit;

namespace TicketFlow.UnitTests;

/// <summary>
/// Demonstrates CD Ch.12 Fig. 12.2 (p. 335): Abstracting database access so unit tests
/// run instantaneously with zero SQL Server dependency.
/// </summary>
public class EventRepositoryAbstractionTests
{
    private sealed class FakeEventRepository : IEventRepository
    {
        private readonly List<EventCategory> _categories =
        [
            new() { Id = 1, Code = "TECH", Name = "Tech Conferences" }
        ];
        private readonly List<EventItem> _events = [];
        private readonly List<Order> _orders = [];

        public Task<IReadOnlyList<EventCategory>> GetCategoriesAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EventCategory>>(_categories);

        public Task<IReadOnlyList<EventItem>> GetEventsAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<EventItem>>(_events);

        public Task<EventItem> CreateEventAsync(string title, decimal price, int categoryId, CancellationToken ct = default)
        {
            var item = new EventItem { Id = _events.Count + 1, Title = title, Price = price, CategoryId = categoryId };
            _events.Add(item);
            return Task.FromResult(item);
        }

        public Task<bool> DeleteEventAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_events.RemoveAll(e => e.Id == id) > 0);

        public Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Order>>(_orders);

        public Task<Order?> CreateOrderAsync(int eventItemId, string customerName, int quantity, CancellationToken ct = default)
        {
            if (!_events.Any(e => e.Id == eventItemId)) return Task.FromResult<Order?>(null);
            var order = new Order { Id = _orders.Count + 1, EventItemId = eventItemId, CustomerName = customerName, Quantity = quantity };
            _orders.Add(order);
            return Task.FromResult<Order?>(order);
        }
    }

    [Fact]
    public async Task CreateOrder_ForExistingEvent_SucceedsWithoutDatabase()
    {
        IEventRepository repo = new FakeEventRepository();
        var ev = await repo.CreateEventAsync("DevOps Summit", 120m, 1);

        var order = await repo.CreateOrderAsync(ev.Id, "Ada Lovelace", 2);

        Assert.NotNull(order);
        Assert.Equal(2, order.Quantity);
    }

    [Fact]
    public async Task CreateOrder_ForMissingEvent_ReturnsNull()
    {
        IEventRepository repo = new FakeEventRepository();
        var order = await repo.CreateOrderAsync(999, "Grace Hopper", 1);
        Assert.Null(order);
    }
}
