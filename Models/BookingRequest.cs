
namespace ApiTesting.Models;

public class BookingRequest
{
    public string Firstname { get; set; } = "";

    public string Lastname { get; set; } = "";

    public int Totalprice { get; set; }

    public bool Depositpaid { get; set; }

    public BookingDates Bookingdates { get; set; } = new();

    public string Additionalneeds { get; set; } = "";
}

public class BookingDates
{
    public string Checkin { get; set; } = "";

    public string Checkout { get; set; } = "";
}
