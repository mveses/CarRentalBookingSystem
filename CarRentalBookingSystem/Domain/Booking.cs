namespace CarRentalBookingSystem
{
    public sealed class Booking
    {
        public Guid Id { get; init; }
        public Guid OfferId { get; init; }
        public string ConfirmationNumber { get; init; } = default!;
        public DateTimeOffset CreatedAt { get; init; }
    }
}
