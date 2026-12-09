using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BookstoreArchitecture.Infrastructure;

// This class is obviously poorly made. Dont get too inspired by it.
public static class InfrastructureSetup
{
    public static async Task<IServiceCollection> AddInfrastructureAsync(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        string connectionString;
        if (environment.IsDevelopment())
        {
            connectionString = configuration.GetConnectionString("Bookstore")
                ?? throw new InvalidOperationException(
                    "Connection string 'Bookstore' is required in the Development environment.");
        }
        else
        {
            var client = new SecretClient(
                new Uri("https://bookstorearchitecturekv.vault.azure.net/"),
                new DefaultAzureCredential());
            var secret = await client.GetSecretAsync("BookstoreDbConnectionString");
            connectionString = secret.Value.Value;
        }

        services.AddDbContext<BookstoreDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}
