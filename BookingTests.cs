
using System.Net;
using System.Net.Http.Json;
using ApiTesting.Clients;
using ApiTesting.Fixtures;
using ApiTesting.Models;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace ApiTesting;

public class BookingTests : IClassFixture<ApiTestFixture>, IDisposable
{
    private readonly IServiceScope _scope;
    private readonly IApiClient _apiClient;
    private readonly AuthClient _authClient;
    private readonly BookingClient _bookingClient;

    private readonly ITestOutputHelper _helper;

    public BookingTests(ApiTestFixture fixture, ITestOutputHelper helper)
    {
        _scope = fixture.CreateScope();

        var services = _scope.ServiceProvider;
        _apiClient = services.GetRequiredService<IApiClient>();
        _authClient = services.GetRequiredService<AuthClient>();
        _bookingClient = services.GetRequiredService<BookingClient>();
        _helper = helper;
    }

    public void Dispose()
    {
        _scope.Dispose();
    }

    [Fact]
    public async Task Complete_CRUD_With_Authentication()
    {
        // 3. Authenticate
        string token = await _authClient.LoginAsync();

        token.Should().NotBeNullOrEmpty();

        _apiClient.SetAuthenticationToken(token);

        // 4. Prepare booking data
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

        // 5. CREATE - POST
        var createResponse =
            await _bookingClient.CreateBookingAsync(booking);

        createResponse.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var createdBooking =
            await createResponse.Content
                .ReadFromJsonAsync<BookingResponse>();

     

        int bookingId = createdBooking!.BookingId;
 
        bookingId.Should().BeGreaterThan(0);

        // 6. READ - GET
        var getResponse =
            await _bookingClient.GetBookingAsync(bookingId);

        getResponse.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var bookingDetails =
            await getResponse.Content
                .ReadFromJsonAsync<BookingDetails>();
                  _helper.WriteLine(bookingDetails.Firstname);

        bookingDetails!.Firstname.Should().Be("John");

        bookingDetails.Lastname.Should().Be("Smith");

        var bookingInfo = await _bookingClient.GetBookingAsync()

        // 7. UPDATE - PUT
        booking.Firstname = "David";

        booking.Totalprice = 700;

        var updateResponse =
            await _bookingClient.UpdateBookingAsync(
                bookingId, booking);

        updateResponse.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        // 8. Verify updated booking
        var verifyResponse =
            await _bookingClient.GetBookingAsync(bookingId);

        var updatedDetails =
            await verifyResponse.Content
                .ReadFromJsonAsync<BookingDetails>();

        updatedDetails!.Firstname.Should().Be("David");

        updatedDetails.Totalprice.Should().Be(700);

        // 9. DELETE
        var deleteResponse =
            await _bookingClient.DeleteBookingAsync(bookingId);

        deleteResponse.StatusCode.Should()
            .Be(HttpStatusCode.Created);

        // 10. Verify deletion
        var finalResponse =
            await _bookingClient.GetBookingAsync(bookingId);

        finalResponse.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);
    }
}
