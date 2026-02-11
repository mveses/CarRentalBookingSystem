namespace CarRentalBookingSystem
{
    public sealed class Offer
    {
        public Guid Id { get; init; }
        public string VehicleGroup { get; init; } = default!;
        public Money TotalPrice { get; init; } = default!;
        public DateTimeOffset PriceGuaranteedUntil { get; init; }
        public bool IsBooked { get; set; } = false;
    }
}
