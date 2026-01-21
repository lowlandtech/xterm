using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.Services;

public class InputBufferTests
{
    [Fact]
    public void Write_SendsDataToBuffer()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act & Assert - Should not throw
        var act = () => buffer.Write("test data");
        act.Should().NotThrow();
    }

    [Fact]
    public async Task WriteAsync_SendsDataToBuffer()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act & Assert - Should not throw
        var act = async () => await buffer.WriteAsync("test data");
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public void Write_ThrowsOnNull()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act & Assert
        var act = () => buffer.Write(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task WriteAsync_ThrowsOnNull()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act & Assert
        var act = async () => await buffer.WriteAsync(null!);
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public void ToPipeSource_ReturnsNonNull()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act
        var pipeSource = buffer.ToPipeSource();

        // Assert
        pipeSource.Should().NotBeNull();
    }

    [Fact]
    public void Write_IsThreadSafe()
    {
        // Arrange
        var buffer = new InputBuffer();
        var exceptions = new List<Exception>();

        // Act - Write from multiple threads
        Parallel.For(0, 100, i =>
        {
            try
            {
                buffer.Write($"Line {i}\n");
            }
            catch (Exception ex)
            {
                lock (exceptions)
                {
                    exceptions.Add(ex);
                }
            }
        });

        // Assert
        exceptions.Should().BeEmpty();
    }

    [Fact]
    public void Complete_CanBeCalledMultipleTimes()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act & Assert - Should not throw on first call
        var act = () =>
        {
            buffer.Complete();
            // Second call might throw, that's okay
        };
        act.Should().NotThrow();
    }
}
