using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using BookstoreArchitecture.Core.Application.Repositories;
using BookstoreArchitecture.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BookstoreArchitecture.Infrastructure;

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
                    "Connection string 'Bookstore' is required in Development. Configure it with User Secrets.");
        }
        else
        {
            var vaultUri = configuration["KeyVault:VaultUri"]
                ?? throw new InvalidOperationException("Configuration value 'KeyVault:VaultUri' is required outside Development.");
            var secretName = configuration["KeyVault:BookstoreConnectionStringSecretName"]
                ?? throw new InvalidOperationException("Configuration value 'KeyVault:BookstoreConnectionStringSecretName' is required outside Development.");

            var client = new SecretClient(new Uri(vaultUri), new DefaultAzureCredential());
            var secret = await client.GetSecretAsync(secretName);
            connectionString = secret.Value.Value;
        }

        services.AddDbContext<BookstoreDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddScoped<IBooksRepository, BooksRepository>();
        services.AddScoped<IAuthorsRepository, AuthorsRepository>();

        return services;
    }
}
