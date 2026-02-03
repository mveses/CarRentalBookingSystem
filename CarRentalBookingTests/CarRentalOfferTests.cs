using CarRentalBookingSystem;

namespace CarRentalOfferTests
{
    public sealed class CarRentalOfferTests
    {
        private readonly OfferService _offerService = new();
        private readonly BookingService _bookingService;

        public CarRentalOfferTests()
        {
            _bookingService = new BookingService(_offerService);
        }

        [Fact]
        public async Task Same_offer_cannot_be_booked_twice()
        {
            var offer = (await _offerService.SearchOffers(
                new SearchRequest(), CancellationToken.None)).First();

            var firstResult = await _bookingService.CreateBooking(
                new CreateBookingCommand
                {
                    OfferId = offer.Id,
                    IdempotencyKey = "idempotency_key_1"
                },
                CancellationToken.None);

            var secondResult = await _bookingService.CreateBooking(
                new CreateBookingCommand
                {
                    OfferId = offer.Id,
                    IdempotencyKey = "idempotency_key_2"
                },
                CancellationToken.None);

            Assert.True(firstResult.IsSuccess);
            Assert.False(secondResult.IsSuccess);
        }
    }

}