namespace ApiTesting.Models;

public class UsersResponse
{
    public List<UserResponse> Data { get; set; } = [];

    public UsersPagination? Pagination { get; set; }

    public UsersMeta? Meta { get; set; }
}

public class SingleUserResponse
{
    public UserResponse? Data { get; set; }

    public UsersMeta? Meta { get; set; }
}

public class UserResponse
{
    public int Id { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public string Username { get; set; } = "";

    public string Email { get; set; } = "";

    public string Role { get; set; } = "";

    public string Status { get; set; } = "";

    public string Avatar { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }
}

public class UsersPagination
{
    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public bool HasNext { get; set; }

    public bool HasPrev { get; set; }
}

public class UsersMeta
{
    public string RequestId { get; set; } = "";

    public double ResponseTimeMs { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    public string ApiVersion { get; set; } = "";
}