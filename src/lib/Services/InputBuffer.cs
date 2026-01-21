using System.IO.Pipelines;
using System.Text;
using CliWrap;

namespace LowlandTech.Components.Xterm.Services;

/// <summary>
/// A thread-safe input buffer that can be used as a pipe source for CliWrap.
/// </summary>
public sealed class InputBuffer
{
    private readonly Pipe _pipe = new();
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    /// <summary>
    /// Writes data to the input buffer.
    /// </summary>
    /// <param name="data">The data to write.</param>
    public void Write(string data)
    {
        ArgumentNullException.ThrowIfNull(data);

        _writeLock.Wait();
        try
        {
            var bytes = Encoding.UTF8.GetBytes(data);
            var memory = _pipe.Writer.GetMemory(bytes.Length);
            bytes.AsSpan().CopyTo(memory.Span);
            _pipe.Writer.Advance(bytes.Length);
            _pipe.Writer.FlushAsync().AsTask().GetAwaiter().GetResult();
        }
        finally
        {
            _writeLock.Release();
        }
    }

    /// <summary>
    /// Writes data to the input buffer asynchronously.
    /// </summary>
    /// <param name="data">The data to write.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task WriteAsync(string data, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(data);

        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            var bytes = Encoding.UTF8.GetBytes(data);
            await _pipe.Writer.WriteAsync(bytes, cancellationToken);
            await _pipe.Writer.FlushAsync(cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    /// <summary>
    /// Completes the input buffer, signaling no more data will be written.
    /// </summary>
    public void Complete()
    {
        _pipe.Writer.Complete();
    }

    /// <summary>
    /// Converts this buffer to a CliWrap PipeSource.
    /// </summary>
    /// <returns>A pipe source that reads from this buffer.</returns>
    public PipeSource ToPipeSource()
    {
        return PipeSource.FromStream(_pipe.Reader.AsStream());
    }
}
