namespace CarRentalBookingSystem
{
    public sealed class OfferService
    {
        private static List<Offer> _offers = new List<Offer>
            {
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Economy",
                TotalPrice = new Money(80, "EUR"),
                PriceGuaranteedUntil = DateTimeOffset.UtcNow.AddMinutes(1)
            },
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Luxury",
                TotalPrice = new Money(240, "EUR"),
                PriceGuaranteedUntil = DateTimeOffset.UtcNow.AddMinutes(1)
            },
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Van",
                TotalPrice = new Money(220, "EUR"),
                PriceGuaranteedUntil = DateTimeOffset.UtcNow.AddMinutes(1)
            },
            new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Electric",
                TotalPrice = new Money(100, "EUR"),
                PriceGuaranteedUntil = DateTimeOffset.UtcNow.AddMinutes(1)
            }
        };

        public Task<IReadOnlyList<Offer>> SearchOffers(
            SearchRequest request,
            CancellationToken ct)
        {
            return Task.FromResult<IReadOnlyList<Offer>>(_offers.ToList());
        }

        public Task<bool> MarkAsBooked(Guid offerId)
        {
            var offer = _offers.FirstOrDefault(x => x.Id == offerId);
            if(offer is null)
                return Task.FromResult(false);

            offer.IsBooked = true;
            return Task.FromResult(true);
        }

        public Offer? GetOffer(Guid id) =>
            _offers.SingleOrDefault(o => o.Id == id);

        public void AddOffer(Offer offer) => _offers.Add(offer);
    }

}
