using Bookings.Domain.Exceptions;

namespace Bookings.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? TraceParent { get; set; }

    private Booking()
    {
    }

    public static Booking CreatePending(Guid eventId, Guid userId, string? traceParent = null)
    {
        return new Booking
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserId = userId,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            TraceParent = traceParent
        };
    }

    public void Confirm()
    {
        EnsurePending(nameof(Confirm));

        Status = BookingStatus.Confirmed;
        ProcessedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status == BookingStatus.Cancelled || Status == BookingStatus.Rejected)
        {
            throw new DomainValidationException($"Cannot reject a booking in status {Status}");
        }

        Status = BookingStatus.Rejected;
        ProcessedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
        {
            throw new DomainValidationException("Booking is already cancelled");
        }

        Status = BookingStatus.Cancelled;
        ProcessedAt = DateTime.UtcNow;
    }

    private void EnsurePending(string operation)
    {
        if (Status != BookingStatus.Pending)
        {
            throw new DomainValidationException(
                $"Cannot {operation.ToLowerInvariant()} a booking in status {Status}: only pending bookings can be processed");
        }
    }
}
