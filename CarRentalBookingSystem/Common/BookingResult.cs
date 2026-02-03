namespace CarRentalBookingSystem
{
    public sealed class BookingResult
    {
        public Guid BookingId { get; init; }
        public string ConfirmationNumber { get; init; } = default!;
    }
}
