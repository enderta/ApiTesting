
namespace ApiTesting.Models;

public class BookingResponse
{
    public int BookingId { get; set; }
}
public class BookingResponseAllId
{
    public int BookingId { get; set; }
}

public class BookingDetails
{
    public string Firstname { get; set; } = "";

    public string Lastname { get; set; } = "";

    public int Totalprice { get; set; }

    public bool Depositpaid { get; set; }

    public BookingDates Bookingdates { get; set; } = new();

    public string Additionalneeds { get; set; } = "";
}
