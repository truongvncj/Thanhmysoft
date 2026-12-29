using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading.Channels;

namespace SaleManagerApi.Services;

public class PickerRealtimeEvent
{
    public long Version { get; set; }
    public int KhohangId { get; set; }
    public int? TicketId { get; set; }
    public string EventType { get; set; } = string.Empty; // select | join | confirm | undo | complete
    public string BienSo { get; set; } = string.Empty;
    public string ActorMnv { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime At { get; set; }
}

public class PickerRealtimeService
{
    private long _globalVersion;
    private readonly ConcurrentDictionary<int, long> _warehouseVersions = new();
    private readonly ConcurrentDictionary<int, PickerRealtimeEvent> _lastWarehouseEvents = new();
    private readonly ConcurrentDictionary<int, SemaphoreSlim> _ticketLocks = new();
    private readonly ConcurrentDictionary<Guid, (int? KhohangId, Channel<PickerRealtimeEvent> Channel)> _subscribers = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public SemaphoreSlim GetTicketLock(int ticketId)
    {
        return _ticketLocks.GetOrAdd(ticketId, _ => new SemaphoreSlim(1, 1));
    }

    public (long Version, PickerRealtimeEvent? LastEvent) GetVersion(int? khohangId)
    {
        if (khohangId.HasValue && khohangId.Value > 0)
        {
            var v = _warehouseVersions.TryGetValue(khohangId.Value, out var val) ? val : 0;
            _lastWarehouseEvents.TryGetValue(khohangId.Value, out var ev);
            return (v, ev);
        }

        return (Interlocked.Read(ref _globalVersion), null);
    }

    public PickerRealtimeEvent Publish(
        int khohangId,
        int? ticketId,
        string eventType,
        string bienSo,
        string? actorMnv,
        string? actorName,
        string message)
    {
        var version = Interlocked.Increment(ref _globalVersion);
        if (khohangId > 0)
        {
            _warehouseVersions[khohangId] = version;
        }

        var ev = new PickerRealtimeEvent
        {
            Version = version,
            KhohangId = khohangId,
            TicketId = ticketId,
            EventType = eventType,
            BienSo = bienSo ?? string.Empty,
            ActorMnv = actorMnv ?? string.Empty,
            ActorName = string.IsNullOrWhiteSpace(actorName) ? (actorMnv ?? string.Empty) : actorName,
            Message = message,
            At = DateTime.UtcNow.AddHours(7)
        };

        if (khohangId > 0)
        {
            _lastWarehouseEvents[khohangId] = ev;
        }

        foreach (var kv in _subscribers)
        {
            var (subKho, channel) = kv.Value;
            if (!subKho.HasValue || subKho.Value == 0 || khohangId == 0 || subKho.Value == khohangId)
            {
                channel.Writer.TryWrite(ev);
            }
        }

        return ev;
    }

    public (Guid SubscriptionId, ChannelReader<PickerRealtimeEvent> Reader) Subscribe(int? khohangId)
    {
        var id = Guid.NewGuid();
        var channel = Channel.CreateBounded<PickerRealtimeEvent>(new BoundedChannelOptions(64)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = false
        });
        _subscribers[id] = (khohangId, channel);
        return (id, channel.Reader);
    }

    public void Unsubscribe(Guid subscriptionId)
    {
        if (_subscribers.TryRemove(subscriptionId, out var entry))
        {
            entry.Channel.Writer.TryComplete();
        }
    }

    public static string Serialize(PickerRealtimeEvent ev) => JsonSerializer.Serialize(ev, JsonOptions);
}
