using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "05")]
public class SC05_WriteAsyncThrowsOnNull : Scenario
{
    private Services.InputBuffer _buffer = null!;

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    [Fact(DisplayName = "Then an ArgumentNullException should be thrown")]
    [Trait(Spec.UAC, "07")]
    public async Task UAC07_WriteAsyncShouldThrowArgumentNullException()
    {
        _buffer = new Services.InputBuffer();
        var act = async () => await _buffer.WriteAsync(null!);
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
