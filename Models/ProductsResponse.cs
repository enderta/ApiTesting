namespace ApiTesting.Models;

public class ProductsResponse
{
    public List<ProductResponse> Data { get; set; } = [];

    public ProductsPagination? Pagination { get; set; }

    public ProductsMeta? Meta { get; set; }
}

public class SingleProductResponse
{
    public ProductResponse? Data { get; set; }

    public ProductsMeta? Meta { get; set; }
}

public class ProductResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Sku { get; set; } = "";

    public string Category { get; set; } = "";

    public decimal Price { get; set; }

    public string Currency { get; set; } = "";

    public int Stock { get; set; }

    public double Rating { get; set; }

    public string Status { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }
}

public class ProductsPagination
{
    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public bool HasNext { get; set; }

    public bool HasPrev { get; set; }
}

public class ProductsMeta
{
    public string RequestId { get; set; } = "";

    public double ResponseTimeMs { get; set; }

    public DateTimeOffset Timestamp { get; set; }

    public string ApiVersion { get; set; } = "";
}