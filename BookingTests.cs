
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ApiTesting.Clients;
using ApiTesting.Fixtures;
using ApiTesting.Helpers;
using ApiTesting.Models;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace ApiTesting;

public class BookingTests : IClassFixture<ApiTestFixture>, IDisposable
{
    private readonly IServiceScope _scope;
    private readonly BookingClient _bookingClient;
    private readonly TokenManager _tokenManager;
    private readonly ITestOutputHelper _helper;

    public BookingTests(ApiTestFixture fixture, ITestOutputHelper helper)
    {
        _scope = fixture.CreateScope();

        var services = _scope.ServiceProvider;
        _bookingClient = services.GetRequiredService<BookingClient>();
        _tokenManager = services.GetRequiredService<TokenManager>();
        _helper = helper;
    }

    public void Dispose()
    {
        _scope.Dispose();
    }

    [Fact]
    public async Task Complete_CRUD_With_Authentication()
    {
        var token = await _tokenManager.GetTokenAsync();
        token.Should().NotBeNullOrEmpty();

        var booking = new BookingRequest
        {
            Firstname = "John",
            Lastname = "Smith",
            Totalprice = 500,
            Depositpaid = true,

            Bookingdates = new BookingDates
            {
                Checkin = "2026-12-25",
                Checkout = "2026-12-30"
            },

            Additionalneeds = "Breakfast"
        };

        var bookingId = 0;
        var bookingDeleted = false;

        try
        {
            using var createResponse =
                await _bookingClient.CreateBookingAsync(booking);
            createResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var createdBooking = await createResponse.Content
                .ReadFromJsonAsync<BookingResponse>()
                ?? throw new InvalidOperationException(
                    "The create booking response did not contain a booking ID.");

            bookingId = createdBooking.BookingId;
            bookingId.Should().BeGreaterThan(0);

            using var getResponse =
                await _bookingClient.GetBookingAsync(bookingId);
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var bookingDetails = await getResponse.Content
                .ReadFromJsonAsync<BookingDetails>()
                ?? throw new InvalidOperationException(
                    "The get booking response did not contain booking details.");

            _helper.WriteLine(
                $"Retrieved booking {bookingId} for {bookingDetails.Firstname}.");
            bookingDetails.Firstname.Should().Be("John");
            bookingDetails.Lastname.Should().Be("Smith");

            booking.Firstname = "David";
            booking.Totalprice = 700;

            using var updateResponse =
                await _bookingClient.UpdateBookingAsync(bookingId, booking);
            updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            using var verifyResponse =
                await _bookingClient.GetBookingAsync(bookingId);
            verifyResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var updatedDetails = await verifyResponse.Content
                .ReadFromJsonAsync<BookingDetails>()
                ?? throw new InvalidOperationException(
                    "The updated booking response did not contain booking details.");

            updatedDetails.Firstname.Should().Be("David");
            updatedDetails.Totalprice.Should().Be(700);

            using var deleteResponse =
                await _bookingClient.DeleteBookingAsync(bookingId);
            deleteResponse.StatusCode.Should()
                .Be(HttpStatusCode.Created);
            bookingDeleted = true;

            using var finalResponse =
                await _bookingClient.GetBookingAsync(bookingId);
            finalResponse.StatusCode.Should()
                .Be(HttpStatusCode.NotFound);
        }
        finally
        {
            if (bookingId > 0 && !bookingDeleted)
            {
                using var cleanupResponse =
                    await _bookingClient.DeleteBookingAsync(bookingId);

                if (cleanupResponse.StatusCode != HttpStatusCode.Created &&
                    cleanupResponse.StatusCode != HttpStatusCode.NotFound)
                {
                    throw new InvalidOperationException(
                        $"Booking cleanup returned unexpected status code " +
                        $"{(int)cleanupResponse.StatusCode} ({cleanupResponse.StatusCode}).");
                }
            }
        }
    }
    [Fact]
    public async Task BookingCrud()
    {
        var token = await _tokenManager.GetTokenAsync();
       // _helper.WriteLine(token); 

        using var allBookings = await _bookingClient.GetBookingAllIdsAsync();

        allBookings.StatusCode.Should().Be(HttpStatusCode.OK);

        var allBookingRes = await allBookings.Content
            .ReadFromJsonAsync<List<BookingResponse>>();

       _helper.WriteLine($"First booking ID: {allBookingRes[0]}");


    }

}
