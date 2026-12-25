using System.Net;
using System.Net.Http.Json;
using ApiTesting.Clients;
using ApiTesting.Fixtures;
using ApiTesting.Helpers;
using ApiTesting.Models;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace ApiTesting.Tests;

public class ProductsTest : IClassFixture<ApiTestFixture>, IDisposable
{
     private readonly IServiceScope _scope;
    private readonly ProductsClient _productClient;
    private readonly TokenManager _tokenManager;
    private readonly ITestOutputHelper _helper;

    public ProductsTest(ApiTestFixture fixture, ITestOutputHelper helper)
    {
        _scope = fixture.CreateScope();

        var services = _scope.ServiceProvider;
        _productClient = services.GetRequiredService<ProductsClient>();
        _tokenManager = services.GetRequiredService<TokenManager>();
        _helper = helper;
    }

    [Fact]
     public async Task ProductTest()
    {
        var token = await _tokenManager.GetTokenAsync();
        token.Should().NotBeNullOrEmpty();
        
        using var getAllPros = await _productClient.GetAllProductsAsync();
        getAllPros.StatusCode.Should().Be(HttpStatusCode.OK);
        var allBody = await getAllPros.Content.ReadFromJsonAsync<ProductsResponse>()
            ?? throw new InvalidOperationException(
                "The products endpoint returned an empty response.");
        allBody.Data.Should().NotBeEmpty();
       // foreach (var v in allBody.Data)
        //{
          //  _helper.WriteLine(v.Category);
        //}

        var proBdy = new ProductsRequest
        {
            Name = $"Test Product {Guid.NewGuid():N}",
            Price = Random.Shared.Next(1000, 100000) / 100m,
            Category = "Peripherals",
            Stock = Random.Shared.Next(1, 501)
        };

        using var oneProd = await _productClient.CreateProductAsync(proBdy);
        oneProd.StatusCode.Should().Be(HttpStatusCode.Created);

        var oneProdResp =
            await oneProd.Content.ReadFromJsonAsync<SingleProductResponse>()
            ?? throw new InvalidOperationException(
                "The create product endpoint returned an empty response.");
        var createdProduct = oneProdResp.Data
            ?? throw new InvalidOperationException(
                "The create product response did not contain product data.");
        createdProduct.Name.Should().Be(proBdy.Name);
        createdProduct.Price.Should().Be(proBdy.Price);
        createdProduct.Category.Should().Be(proBdy.Category);
        createdProduct.Stock.Should().Be(proBdy.Stock);

         _helper.WriteLine(createdProduct.Id.ToString()+" "+createdProduct.Category);

         var existingProductId = allBody.Data[0].Id;
         using var getOnePro = await _productClient.GetProductAsync(existingProductId);
         getOnePro.StatusCode.Should().Be(HttpStatusCode.OK);
         var getOneRes = await getOnePro.Content.ReadFromJsonAsync<SingleProductResponse>();

         var getOneProduct = getOneRes?.Data
             ?? throw new InvalidOperationException(
                 "The get product endpoint returned no product data.");
         getOneProduct.Id.Should().Be(existingProductId);
         _helper.WriteLine(getOneProduct.Id.ToString()+" "+getOneProduct.Category);

     
    }

     public void Dispose()
     {
         _scope.Dispose();
     }
}