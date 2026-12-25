
using ApiTesting.Models;

namespace ApiTesting.Clients;

public sealed class BookingClient : BaseApiClient
{
    public BookingClient(IApiClient apiClient)
        : base(apiClient)
    {
    }

    public async Task<HttpResponseMessage> CreateBookingAsync(
        BookingRequest booking,
        CancellationToken cancellationToken = default)
    {
        return await PostAsync(
            "/booking",
            booking,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> GetBookingAsync(
        int bookingId,
        CancellationToken cancellationToken = default)
    {
        return await GetAsync(
            $"/booking/{bookingId}",
            cancellationToken);
    }
    public async Task<HttpResponseMessage> GetBookingAllIdsAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetAsync(
            $"/booking",
            cancellationToken);
    }

    public async Task<HttpResponseMessage> UpdateBookingAsync(
        int bookingId,
        BookingRequest booking,
        CancellationToken cancellationToken = default)
    {
        return await PutAsync(
            $"/booking/{bookingId}",
            booking,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> DeleteBookingAsync(
        int bookingId,
        CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(
            $"/booking/{bookingId}",
            cancellationToken);
    }
}
