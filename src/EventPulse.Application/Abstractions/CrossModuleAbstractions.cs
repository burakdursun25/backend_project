namespace EventPulse.Application.Abstractions;

public interface ICacheInvalidator
{
    ValueTask EvictByTagAsync(string tag, CancellationToken cancellationToken = default);
}

public interface IEventRealtimeNotifier
{
    Task NotifySeatCountChangedAsync(Guid eventId, int remainingSeats, CancellationToken cancellationToken = default);
    Task NotifyEventStatusChangedAsync(Guid eventId, string status, CancellationToken cancellationToken = default);
}
