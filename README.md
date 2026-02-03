1. Domain Model
-------------------------------------------------------------------------------------------------------------------------------
Offer represents a generated car rental offer with a guaranteed total price valid until a specific date and time.
Booking represents a confirmed reservation which is created from an existing offer. 
Money models a monetary amount and currency.

2. Key Invariants
-------------------------------------------------------------------------------------------------------------------------------
- A booking can be created only if the offer exists;
- An offer can only be booked only once;
- PriceGuaranteedUntil must be greater or equal than current time for offer to be still active;
- Booking is idempotent for each IdempotencyKey;

3. Price Guarantee enforcement
-------------------------------------------------------------------------------------------------------------------------------
Price guarantee is enforced by comparing DateTimeOffset.UtcNow with offers PriceGuaranteedUntil while booking is being created.

4. Idempotency implementation
-------------------------------------------------------------------------------------------------------------------------------
Idempotency is implemented by adding IdempotencyKey to created bookings.
If the same key is used again, then previously created booking is returned instead.

5. Trade-offs & possible improvements
-------------------------------------------------------------------------------------------------------------------------------
- In-memory storage is used for simplicity;
- In real situation (e.g. production), bookings should be saved to database with unique constraints for idempotency keys;
- Offer locking if booking is started and setting some timeout or on unsuccesful result of booking could be added;