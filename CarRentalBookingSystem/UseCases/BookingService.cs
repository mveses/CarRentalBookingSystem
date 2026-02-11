namespace CarRentalBookingSystem
{
    public sealed class BookingService
    {
        private readonly OfferService _offerService;

        private readonly Dictionary<Guid, Booking> _bookingsByOffer = new();
        private readonly Dictionary<string, Booking> _bookingsByIdempotencyKey = new();

        public BookingService(OfferService offerService)
        {
            _offerService = offerService;
        }

        public Task<Result<BookingResult>> CreateBooking(
            CreateBookingCommand command,
            CancellationToken ct)
        {
            if (_bookingsByIdempotencyKey.TryGetValue(command.IdempotencyKey, out var existing))
            {
                return Task.FromResult(Result<BookingResult>.Success(
                    new BookingResult
                    {
                        BookingId = existing.Id,
                        ConfirmationNumber = existing.ConfirmationNumber
                    }));
            }

            var offer = _offerService.GetOffer(command.OfferId);
            if (offer is null)
                return Task.FromResult(Result<BookingResult>.Failure("Offer was not found!"));

            if (offer.IsBooked)
                return Task.FromResult(Result<BookingResult>.Failure("Offer is not active anymore!"));

            if (DateTimeOffset.UtcNow >= offer.PriceGuaranteedUntil)
                return Task.FromResult(Result<BookingResult>.Failure("Price guarantee has expired!"));

            if (_bookingsByOffer.ContainsKey(offer.Id))
                return Task.FromResult(Result<BookingResult>.Failure("Offer is not active anymore!"));

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                OfferId = offer.Id,
                ConfirmationNumber = $"booking_confirmation_{Guid.NewGuid():N}".ToUpperInvariant(),
                CreatedAt = DateTimeOffset.UtcNow
            };

            _bookingsByOffer[offer.Id] = booking;
            _bookingsByIdempotencyKey[command.IdempotencyKey] = booking;

            _ = _offerService.MarkAsBooked(offer.Id);

            return Task.FromResult(Result<BookingResult>.Success(
                new BookingResult
                {
                    BookingId = booking.Id,
                    ConfirmationNumber = booking.ConfirmationNumber
                }));
        }
    }

}
