using ApiTesting.Clients;
using ApiTesting.Configuration;
using ApiTesting.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApiTesting.Fixtures;

public sealed class ApiTestFixture : IDisposable
{
    private readonly ServiceProvider _serviceProvider;

    public ApiTestFixture()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: false,
                reloadOnChange: false)
            .AddEnvironmentVariables("APITESTING_")
            .Build();

        var apiSettings = ApiSettings.FromConfiguration(configuration);
        var services = new ServiceCollection();

        services.AddHttpClient<ApiClient>(client =>
        {
            // The trailing slash keeps path segments such as /v1 when
            // relative endpoints are resolved.
            client.BaseAddress = new Uri(
                apiSettings.BaseAddress.AbsoluteUri.TrimEnd('/') + "/");
            client.Timeout = apiSettings.RequestTimeout;
        });
        services.AddSingleton(apiSettings);
        services.AddScoped<IApiClient>(
            serviceProvider =>
                serviceProvider.GetRequiredService<ApiClient>());

        services.AddScoped<AuthClient>();
        services.AddScoped<BookingClient>();
        services.AddScoped<ProductsClient>();
        services.AddScoped<UsersClient>();
        services.AddScoped<TokenManager>();

        _serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
    }

    public IServiceScope CreateScope()
    {
        return _serviceProvider.CreateScope();
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
    }
}