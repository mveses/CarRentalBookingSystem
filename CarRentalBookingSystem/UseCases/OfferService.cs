namespace CarRentalBookingSystem
{
    public sealed class OfferService
    {
        private readonly List<Offer> _offers = new();

        public Task<IReadOnlyList<Offer>> SearchOffers(
            SearchRequest request,
            CancellationToken ct)
        {
            var now = DateTimeOffset.UtcNow;

            var offers = new[]
            {
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Economy",
                TotalPrice = new Money(80, "EUR"),
                PriceGuaranteedUntil = now.AddMinutes(1)
            },
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Luxury",
                TotalPrice = new Money(240, "EUR"),
                PriceGuaranteedUntil = now.AddMinutes(1)
            },
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Van",
                TotalPrice = new Money(220, "EUR"),
                PriceGuaranteedUntil = now.AddMinutes(1)
            },
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Electric",
                TotalPrice = new Money(100, "EUR"),
                PriceGuaranteedUntil = now.AddMinutes(1)
            }
        };

            _offers.AddRange(offers);
            return Task.FromResult<IReadOnlyList<Offer>>(offers);
        }

        public Offer? GetOffer(Guid id) =>
            _offers.SingleOrDefault(o => o.Id == id);

        public void AddOffer(Offer offer) => _offers.Add(offer);
    }

}
