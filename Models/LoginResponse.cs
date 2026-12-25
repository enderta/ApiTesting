
namespace ApiTesting.Models;

public class LoginResponse
{
    public LoginData? Data { get; set; }

    public LoginMeta? Meta { get; set; }
}

public class LoginData
{
    public string AccessToken { get; set; } = "";

    public string RefreshToken { get; set; } = "";

    public string TokenType { get; set; } = "";

    public int ExpiresIn { get; set; }

    public LoginUser? User { get; set; }
}

public class LoginUser
{
    public int Id { get; set; }

    public string Email { get; set; } = "";

    public string Name { get; set; } = "";

    public string Role { get; set; } = "";
}

public class LoginMeta
{
    public string RequestId { get; set; } = "";

    public double ResponseTimeMs { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    public string ApiVersion { get; set; } = "";
}
