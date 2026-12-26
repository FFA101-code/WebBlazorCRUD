using Api.Controllers;
using Api.Service;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests;

/// <summary>
/// Hosts the real controllers in memory on a private SQLite database. The app's own Program is not
/// used because it applies the SQL Server migrations at startup, which SQLite cannot run.
/// </summary>
public sealed class ApiHost : IAsyncDisposable
{
    // An in-memory SQLite database lives only as long as one connection to it stays open.
    private readonly SqliteConnection _connection;
    private readonly WebApplication _app;

    public HttpClient Client { get; }

    private ApiHost(SqliteConnection connection, WebApplication app)
    {
        _connection = connection;
        _app = app;
        Client = app.GetTestClient();
    }

    public static async Task<ApiHost> StartAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddControllers().AddApplicationPart(typeof(ClientsController).Assembly);
        builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(connection));

        var app = builder.Build();
        app.MapControllers();
        using (var scope = app.Services.CreateScope())
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreated();

        await app.StartAsync();
        return new ApiHost(connection, app);
    }

    /// <summary>Runs a query on the database directly, past the API.</summary>
    public T Query<T>(Func<ApplicationDbContext, T> query)
    {
        using var scope = _app.Services.CreateScope();
        return query(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _app.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
