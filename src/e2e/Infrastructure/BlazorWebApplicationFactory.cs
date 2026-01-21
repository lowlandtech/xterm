using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LowlandTech.Xterm.E2E.Infrastructure;

/// <summary>
/// Custom WebApplicationFactory that starts the Blazor app with Kestrel
/// on a real port for Playwright to connect to.
/// </summary>
/// <typeparam name="TEntryPoint">The entry point class of the application (typically Program).</typeparam>
public class BlazorWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    private IHost? _host;
    private string? _baseAddress;

    public string BaseAddress => _baseAddress ?? throw new InvalidOperationException("Server not started");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        // Configure Kestrel to listen on a random available port
        builder.ConfigureKestrel(options =>
        {
            options.Listen(new System.Net.IPAddress(new byte[] { 127, 0, 0, 1 }), 0); // Port 0 = random available port
        });

        builder.UseEnvironment("Development");
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Create a dummy test host (required by WebApplicationFactory)
        var testHost = builder.Build();

        // Create the real host with Kestrel
        builder.ConfigureWebHost(webHostBuilder =>
        {
            webHostBuilder.UseKestrel();
        });

        _host = builder.Build();
        _host.Start();

        // Get the actual address the server is listening on
        var server = _host.Services.GetRequiredService<IServer>();
        var addresses = server.Features.Get<IServerAddressesFeature>();
        _baseAddress = addresses?.Addresses.FirstOrDefault()
            ?? throw new InvalidOperationException("Could not get server address");

        return testHost;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _host?.Dispose();
        }
        base.Dispose(disposing);
    }
}
