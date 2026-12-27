using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Core.Extensions;
using Xunit;

namespace Enigma.Core.UnitTests.Extensions;

/// <summary>
/// A stream that ends before the requested value is complete raises <see cref="IOException"/> from every read
/// extension, never a value built from the bytes that were there.
/// </summary>
public class StreamExtensionsShortReadTests
{
    // Every read extension with the number of bytes it needs.
    private static readonly Dictionary<string, (int Size, Action<Stream> Read, Func<Stream, CancellationToken, Task> ReadAsync)> Reads = new()
    {
        ["byte"] = (1, stream => stream.ReadBytes(1), (stream, token) => stream.ReadByteAsync(token)),
        ["bytes"] = (5, stream => stream.ReadBytes(5), (stream, token) => stream.ReadBytesAsync(5, token)),
        ["bool"] = (1, stream => stream.ReadBool(), (stream, token) => stream.ReadBoolAsync(token)),
        ["short"] = (2, stream => stream.ReadShort(), (stream, token) => stream.ReadShortAsync(token)),
        ["ushort"] = (2, stream => stream.ReadUShort(), (stream, token) => stream.ReadUShortAsync(token)),
        ["int"] = (4, stream => stream.ReadInt(), (stream, token) => stream.ReadIntAsync(token)),
        ["uint"] = (4, stream => stream.ReadUInt(), (stream, token) => stream.ReadUIntAsync(token)),
        ["long"] = (8, stream => stream.ReadLong(), (stream, token) => stream.ReadLongAsync(token)),
        ["ulong"] = (8, stream => stream.ReadULong(), (stream, token) => stream.ReadULongAsync(token)),
        ["float"] = (4, stream => stream.ReadFloat(), (stream, token) => stream.ReadFloatAsync(token)),
        ["double"] = (8, stream => stream.ReadDouble(), (stream, token) => stream.ReadDoubleAsync(token)),
    };

    public static TheoryData<string> ReadNames => [.. Reads.Keys];

    [Theory]
    [MemberData(nameof(ReadNames))]
    public async Task Read_OneByteMissing_ThrowsIOException(string name)
    {
        var (size, read, readAsync) = Reads[name];
        var tooShort = new byte[size - 1];

        Assert.Throws<IOException>(() => read(new MemoryStream(tooShort)));
        await Assert.ThrowsAsync<IOException>(() => readAsync(new MemoryStream(tooShort), TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(new byte[] { })]                          // no length at all
    [InlineData(new byte[] { 3, 0, 0 })]                  // length cut off
    [InlineData(new byte[] { 3, 0, 0, 0, 0xAA, 0xBB })]   // one byte of the value missing
    public async Task ReadLengthValue_Truncated_ThrowsIOException(byte[] content)
    {
        Assert.Throws<IOException>(() => new MemoryStream(content).ReadLengthValue());
        await Assert.ThrowsAsync<IOException>(
            () => new MemoryStream(content).ReadLengthValueAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(new byte[] { 7 })]                              // tag cut off
    [InlineData(new byte[] { 7, 0, 3, 0, 0 })]                  // length cut off
    [InlineData(new byte[] { 7, 0, 3, 0, 0, 0, 0xAA, 0xBB })]   // one byte of the value missing
    public async Task ReadTagLengthValue_Truncated_ThrowsIOException(byte[] content)
    {
        Assert.Throws<IOException>(() => new MemoryStream(content).ReadTagLengthValue());
        await Assert.ThrowsAsync<IOException>(
            () => new MemoryStream(content).ReadTagLengthValueAsync(cancellationToken: TestContext.Current.CancellationToken));
    }
}
