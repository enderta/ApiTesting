using Microsoft.Extensions.DependencyInjection;
using ApiTesting.Clients;
using System.Net.Http.Headers;

namespace ApiTesting.Fixtures;

public class ApiTestFixture
{
    private readonly ServiceProvider _serviceProvider;

    public ApiTestFixture()
    {
        var services = new ServiceCollection();

        services.AddHttpClient<ApiClient>(client =>
        {
            // Base URL for all API requests
            client.BaseAddress = new Uri(
                "https://restful-booker.herokuapp.com");

            // Tell the API that we want JSON responses
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(
                    "application/json"));
        });
        services.AddSingleton<IApiClient>(
            serviceProvider =>
                serviceProvider.GetRequiredService<ApiClient>());

        // Register our API clients
        services.AddTransient<AuthClient>();
        services.AddTransient<BookingClient>();

        _serviceProvider = services.BuildServiceProvider();
    }

    public IServiceScope CreateScope()
    {
        return _serviceProvider.CreateScope();
    }
}