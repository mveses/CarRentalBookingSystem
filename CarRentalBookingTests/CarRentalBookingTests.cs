using CarRentalBookingSystem;

namespace CarRentalBookingTests
{
    public sealed class CarRentalBookingTests
    {
        private readonly OfferService _offerService = new();
        private readonly BookingService _bookingService;

        public CarRentalBookingTests()
        {
            _bookingService = new BookingService(_offerService);
        }

        [Fact]
        public async Task Booking_fails_if_price_guarantee_expired()
        {
            var offer = new Offer
            {
                Id = Guid.NewGuid(),
                VehicleGroup = "Luxury",
                TotalPrice = new Money(240, "EUR"),
                PriceGuaranteedUntil = DateTimeOffset.UtcNow.AddSeconds(-1)
            };

            _offerService.AddOffer(offer);

            var result = await _bookingService.CreateBooking(
                new CreateBookingCommand
                {
                    OfferId = offer.Id,
                    IdempotencyKey = "idempotency_key_1"
                },
                CancellationToken.None);

            Assert.False(result.IsSuccess);
        }

        [Fact]
        public async Task Booking_is_idempotent_for_same_key()
        {
            var offer = (await _offerService.SearchOffers(
                new SearchRequest(), CancellationToken.None)).First();

            var command = new CreateBookingCommand
            {
                OfferId = offer.Id,
                IdempotencyKey = "idempotency_key_1"
            };

            var firstResult = await _bookingService.CreateBooking(command, CancellationToken.None);
            var secondResult = await _bookingService.CreateBooking(command, CancellationToken.None);

            Assert.True(firstResult.IsSuccess);
            Assert.Equal(firstResult.Value!.BookingId, secondResult.Value!.BookingId);
        }

        [Fact]
        public async Task CreateBooking_Should_Fail_When_Offer_Is_Already_Booked()
        {
            var offerService = new OfferService();
            var bookingService = new BookingService(offerService);

            var offer = (await offerService
                .SearchOffers(new SearchRequest(), CancellationToken.None))
                .First();

            var firstCommand = new CreateBookingCommand
            {
                OfferId = offer.Id,
                IdempotencyKey = "idempotency_key_1"
            };

            var secondCommand = new CreateBookingCommand
            {
                OfferId = offer.Id,
                IdempotencyKey = "idempotency_key_2"
            };

            var firstResult = await bookingService
                .CreateBooking(firstCommand, CancellationToken.None);

            var secondResult = await bookingService
                .CreateBooking(secondCommand, CancellationToken.None);

            Assert.True(firstResult.IsSuccess);
            Assert.False(secondResult.IsSuccess);
            Assert.Equal("Offer is not active anymore!", secondResult.Error);
        }
    }

}