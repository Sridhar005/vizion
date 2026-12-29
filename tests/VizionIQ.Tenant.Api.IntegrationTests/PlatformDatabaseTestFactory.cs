using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VizionIQ.Platform.Infrastructure.Persistence;

namespace VizionIQ.Platform.Api.IntegrationTests;

public sealed class PlatformDatabaseTestFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<
                IDbContextOptionsConfiguration<PlatformDbContext>>();

            services.RemoveAll<
                DbContextOptions<PlatformDbContext>>();

            services.AddDbContext<PlatformDbContext>(
                (serviceProvider, options) =>
                {
                    var configuration = serviceProvider
                        .GetRequiredService<IConfiguration>();

                    var connectionString = configuration
                        .GetConnectionString(
                            "PlatformTestDatabase");

                    if (string.IsNullOrWhiteSpace(
                        connectionString))
                    {
                        throw new InvalidOperationException(
                            "PlatformTestDatabase connection string is missing.");
                    }

                    var builder =
                        new Npgsql.NpgsqlConnectionStringBuilder(
                            connectionString);

                    if (!string.Equals(
                        builder.Database,
                        "vizioniq_test",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Database tests must use vizioniq_test.");
                    }

                    options.UseNpgsql(
                        connectionString,
                        npgsql => npgsql.MigrationsHistoryTable(
                            "__EFMigrationsHistory",
                            "platform"));
                });
        });
    }
}