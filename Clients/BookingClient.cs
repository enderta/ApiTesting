
using ApiTesting.Models;

namespace ApiTesting.Clients;

public class BookingClient : BaseApiClient
{

    public BookingClient(IApiClient apiClient) : base(apiClient)
    {
       
    }

    // CREATE
    public async Task<HttpResponseMessage> CreateBookingAsync(
        BookingRequest booking)
    {
        return await PostAsync(
            "/booking", booking);
    }

    // READ
    public async Task<HttpResponseMessage> GetBookingAsync(
        int bookingId)
    {
        return await GetAsync(
            $"/booking/{bookingId}");
    }

    // UPDATE
    public async Task<HttpResponseMessage> UpdateBookingAsync(
        int bookingId,
        BookingRequest booking)
    {
        return await PutAsync(
            $"/booking/{bookingId}", booking);
    }

    // DELETE
    public async Task<HttpResponseMessage> DeleteBookingAsync(
        int bookingId)
    {
        return await DeleteAsync(
            $"/booking/{bookingId}");
    }
}
