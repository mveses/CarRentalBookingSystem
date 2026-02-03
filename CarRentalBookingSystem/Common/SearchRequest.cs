namespace CarRentalBookingSystem
{
    public sealed class SearchRequest
    {
        public DateTimeOffset From { get; init; }
        public DateTimeOffset To { get; init; }
        public string? PickupLocation { get; init; }
        public string? VehicleGroup { get; init; }
    }
}
