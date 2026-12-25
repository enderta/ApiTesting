using ApiTesting.Models;

namespace ApiTesting.Clients;

public sealed class ProductsClient : BaseApiClient
{
    public ProductsClient(IApiClient apiClient)
        : base(apiClient)
    {
    }
public async Task<HttpResponseMessage> CreateProductAsync(
        ProductsRequest Prodcut,
        CancellationToken cancellationToken = default)
    {
        return await PostAsync(
            "products",
            Prodcut,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> GetProductAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        return await GetAsync(
            $"products/{productId}",
            cancellationToken);
    }
    public async Task<HttpResponseMessage> GetAllProductsAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetAsync(
            "products",
            cancellationToken);
    }

    public async Task<HttpResponseMessage> UpdateProductAsync(
        int prodcutId,
        ProductsRequest product,
        CancellationToken cancellationToken = default)
    {
        return await PutAsync(
            $"products/{prodcutId}",
           product,
            cancellationToken);
    }

    public async Task<HttpResponseMessage> DeleteProductAsync(
        int prodcutId,
        CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(
            $"products/{prodcutId}",
            cancellationToken);
    }



}