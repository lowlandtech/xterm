using Microsoft.Extensions.DependencyInjection;
//using LowlandTech.Sample.State;

namespace LowlandTech.Components.Xterm.Tests;

/// <summary>
/// Shell-specific scenario base class.
/// Provides AppStore and AppReducer for MainLayout state tests.
/// </summary>
public abstract class Scenario : LowlandTech.Core.Testing.Scenario
{
    protected readonly ServiceProvider ServiceProvider;
    // protected readonly AppStore Store;
    // protected readonly AppReducer Reducer;

    protected Scenario()
    {
        var services = new ServiceCollection();
        ServiceProvider = services.BuildServiceProvider();
        // Store = new AppStore(ServiceProvider);
        // Reducer = new AppReducer();
    }

    public override void Dispose()
    {
        // Store.Dispose();
        ServiceProvider.Dispose();
        base.Dispose();
    }
}

// Re-export Spec from core for convenience
public static class Spec
{
    public const string SPEC = "SPEC";
    public const string US = LowlandTech.Core.Testing.Spec.US;
    public const string SC = LowlandTech.Core.Testing.Spec.SC;
    public const string UAC = LowlandTech.Core.Testing.Spec.UAC;
}