using System;
using System.IO;
using System.Threading.Tasks;
using Enigma.Core.Extensions;
using Xunit;

namespace Enigma.Core.UnitTests.Extensions;

/// <summary>
/// Argument guards of the byte, length-value and tag-length-value extensions: the exact exception and parameter
/// name, and nothing on the stream when a write is refused.
/// </summary>
public class StreamExtensionsGuardTests
{
    private const Stream? NoStream = null;

    [Fact]
    public async Task NullStream_ThrowsArgumentNullExceptionNamingTheStream()
    {
        var token = TestContext.Current.CancellationToken;
        byte[] data = [1];

        Assert.Equal("stream", Assert.Throws<ArgumentNullException>(() => NoStream!.WriteBytes(data)).ParamName);
        Assert.Equal("stream", Assert.Throws<ArgumentNullException>(() => NoStream!.ReadBytes(1)).ParamName);
        Assert.Equal("stream", Assert.Throws<ArgumentNullException>(() => NoStream!.WriteLengthValue(data)).ParamName);
        Assert.Equal("stream", Assert.Throws<ArgumentNullException>(() => NoStream!.WriteTagLengthValue(1, data)).ParamName);

        await ThrowsForStreamAsync(() => NoStream!.WriteByteAsync(1, token));
        await ThrowsForStreamAsync(() => NoStream!.ReadByteAsync(token));
        await ThrowsForStreamAsync(() => NoStream!.WriteBytesAsync(data, token));
        await ThrowsForStreamAsync(() => NoStream!.ReadBytesAsync(1, token));
        await ThrowsForStreamAsync(() => NoStream!.WriteLengthValueAsync(data, token));
        await ThrowsForStreamAsync(() => NoStream!.WriteTagLengthValueAsync(1, data, token));

        static async Task ThrowsForStreamAsync(Func<Task> call)
            => Assert.Equal("stream", (await Assert.ThrowsAsync<ArgumentNullException>(call)).ParamName);
    }

    [Fact]
    public async Task NullBytes_ThrowsArgumentNullExceptionNamingTheBytes()
    {
        using var stream = new MemoryStream();

        Assert.Equal("bytes", Assert.Throws<ArgumentNullException>(() => stream.WriteBytes(null!)).ParamName);
        Assert.Equal("bytes", (await Assert.ThrowsAsync<ArgumentNullException>(
            () => stream.WriteBytesAsync(null!, TestContext.Current.CancellationToken))).ParamName);
    }

    [Fact]
    public async Task NegativeCount_ThrowsArgumentOutOfRangeExceptionNamingTheCount()
    {
        using var stream = new MemoryStream([1, 2, 3]);

        Assert.Equal("count", Assert.Throws<ArgumentOutOfRangeException>(() => stream.ReadBytes(-1)).ParamName);
        Assert.Equal("count", (await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => stream.ReadBytesAsync(-1, TestContext.Current.CancellationToken))).ParamName);
        Assert.Equal(0, stream.Position);
    }

    // A record must be refused before its tag or length is written, or the stream is left with half of one.
    [Fact]
    public async Task NullValue_ThrowsBeforeAnythingIsWritten()
    {
        var token = TestContext.Current.CancellationToken;
        using var stream = new MemoryStream();

        Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => stream.WriteLengthValue(null!)).ParamName);
        Assert.Equal("value", Assert.Throws<ArgumentNullException>(() => stream.WriteTagLengthValue(1, null!)).ParamName);
        Assert.Equal("value", (await Assert.ThrowsAsync<ArgumentNullException>(
            () => stream.WriteLengthValueAsync(null!, token))).ParamName);
        Assert.Equal("value", (await Assert.ThrowsAsync<ArgumentNullException>(
            () => stream.WriteTagLengthValueAsync(1, null!, token))).ParamName);

        Assert.Equal(0, stream.Length);
    }
}
