namespace CarRentalBookingSystem
{
    public sealed class CreateBookingCommand
    {
        public Guid OfferId { get; init; }
        public string IdempotencyKey { get; init; } = default!;
    }

}
