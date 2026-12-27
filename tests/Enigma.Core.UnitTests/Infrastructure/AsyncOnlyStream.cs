using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.UnitTests.Infrastructure;

/// <summary>
/// An in-memory stream that refuses synchronous I/O, as an ASP.NET Core request or response body does, and that
/// completes every operation on another thread. <see cref="EndsFlushed"/> tells whether a flush followed the last write.
/// </summary>
internal sealed class AsyncOnlyStream(byte[]? content = null) : Stream
{
    private readonly MemoryStream _inner = content is null ? new MemoryStream() : new MemoryStream(content);

    /// <summary>Called after each completed write.</summary>
    public Action? OnWritten { get; init; }

    public bool EndsFlushed { get; private set; }

    public byte[] ToArray() => _inner.ToArray();

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        return _inner.Read(buffer, offset, count);
    }

    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        _inner.Write(buffer, offset, count);
        EndsFlushed = false;
        OnWritten?.Invoke();
    }

    public override async Task FlushAsync(CancellationToken cancellationToken)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        EndsFlushed = true;
    }

    public override int Read(byte[] buffer, int offset, int count) => throw SynchronousIo();
    public override void Write(byte[] buffer, int offset, int count) => throw SynchronousIo();
    public override void Flush() => throw SynchronousIo();

    public override bool CanRead => true;
    public override bool CanWrite => true;
    public override bool CanSeek => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();

    private static InvalidOperationException SynchronousIo() => new("Synchronous operations are disallowed.");
}
