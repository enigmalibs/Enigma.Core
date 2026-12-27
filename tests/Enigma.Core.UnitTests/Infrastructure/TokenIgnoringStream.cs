using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.UnitTests.Infrastructure;

/// <summary>
/// An in-memory stream that ignores cancellation, as many streams do once an operation has started.
/// <see cref="MemoryStream"/> observes the token itself, which would hide a missing check in the code under test.
/// </summary>
internal sealed class TokenIgnoringStream : MemoryStream
{
    public TokenIgnoringStream()
    {
    }

    public TokenIgnoringStream(byte[] content) : base(content)
    {
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => Task.FromResult(Read(buffer, offset, count));

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        Write(buffer, offset, count);
        return Task.CompletedTask;
    }

    public override Task FlushAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
