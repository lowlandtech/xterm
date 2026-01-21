using LowlandTech.Components.Xterm.State;
using Microsoft.Extensions.DependencyInjection;

namespace LowlandTech.Components.Xterm.Tests;

public abstract class Scenario : LowlandTech.Core.Testing.Scenario
{
    protected readonly ServiceProvider ServiceProvider;
    protected readonly TerminalStore Store;

    protected Scenario()
    {
        var services = new ServiceCollection();
        ServiceProvider = services.BuildServiceProvider();
        Store = new TerminalStore();
    }

    public override void Dispose()
    {
        Store.Dispose();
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