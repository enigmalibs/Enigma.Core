using System;
using System.IO;
using System.Threading.Tasks;
using Enigma.Core.Extensions;
using Xunit;

namespace Enigma.Core.UnitTests.Extensions;

/// <summary>
/// What the typed stream extensions have in common: the exact bytes, reading from a stream that delivers one byte at a
/// time, the stream guard, and no allocation.
/// </summary>
public class StreamExtensionsLittleEndianTests
{
    private static readonly float FloatNaN = BitConverter.UInt32BitsToSingle(0x7FC01234);
    private static readonly double DoubleNaN = BitConverter.UInt64BitsToDouble(0x7FF8000012345678);

    // 41 bytes: every type once, with values whose bytes are all different or whose sign bit is set.
    private static readonly byte[] Expected =
    [
        0x01,
        0xFE, 0xFF,
        0x01, 0xFF,
        0xFE, 0xFF, 0xFF, 0xFF,
        0x04, 0x03, 0x02, 0xF1,
        0xFE, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF,
        0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0xF1,
        0x34, 0x12, 0xC0, 0x7F,
        0x78, 0x56, 0x34, 0x12, 0x00, 0x00, 0xF8, 0x7F,
    ];

    private static void WriteAll(Stream stream)
    {
        stream.WriteBool(true);
        stream.WriteShort(-2);
        stream.WriteUShort(0xFF01);
        stream.WriteInt(-2);
        stream.WriteUInt(0xF1020304);
        stream.WriteLong(-2);
        stream.WriteULong(0xF102030405060708);
        stream.WriteFloat(FloatNaN);
        stream.WriteDouble(DoubleNaN);
    }

    private static bool ReadAllMatches(Stream stream)
        => stream.ReadBool()
           && stream.ReadShort() == -2
           && stream.ReadUShort() == 0xFF01
           && stream.ReadInt() == -2
           && stream.ReadUInt() == 0xF1020304
           && stream.ReadLong() == -2
           && stream.ReadULong() == 0xF102030405060708
           && BitConverter.SingleToUInt32Bits(stream.ReadFloat()) == 0x7FC01234
           && BitConverter.DoubleToUInt64Bits(stream.ReadDouble()) == 0x7FF8000012345678;

    [Fact]
    public void Sync_WritesTheExpectedBytesAndReadsThemBack()
    {
        var stream = new MemoryStream();
        WriteAll(stream);

        Assert.Equal(Expected, stream.ToArray());
        Assert.True(ReadAllMatches(new OneByteAtATimeStream(Expected)));
    }

    [Fact]
    public async Task Async_WritesTheExpectedBytesAndReadsThemBack()
    {
        var token = TestContext.Current.CancellationToken;
        var written = new MemoryStream();
        await written.WriteBoolAsync(true, token);
        await written.WriteShortAsync(-2, token);
        await written.WriteUShortAsync(0xFF01, token);
        await written.WriteIntAsync(-2, token);
        await written.WriteUIntAsync(0xF1020304, token);
        await written.WriteLongAsync(-2, token);
        await written.WriteULongAsync(0xF102030405060708, token);
        await written.WriteFloatAsync(FloatNaN, token);
        await written.WriteDoubleAsync(DoubleNaN, token);
        Assert.Equal(Expected, written.ToArray());

        var stream = new OneByteAtATimeStream(Expected);
        Assert.True(await stream.ReadBoolAsync(token));
        Assert.Equal(-2, await stream.ReadShortAsync(token));
        Assert.Equal(0xFF01, await stream.ReadUShortAsync(token));
        Assert.Equal(-2, await stream.ReadIntAsync(token));
        Assert.Equal(0xF1020304, await stream.ReadUIntAsync(token));
        Assert.Equal(-2, await stream.ReadLongAsync(token));
        Assert.Equal(0xF102030405060708, await stream.ReadULongAsync(token));
        Assert.Equal(0x7FC01234u, BitConverter.SingleToUInt32Bits(await stream.ReadFloatAsync(token)));
        Assert.Equal(0x7FF8000012345678u, BitConverter.DoubleToUInt64Bits(await stream.ReadDoubleAsync(token)));
    }

    [Fact]
    public void Sync_AllocatesNothing()
    {
        var stream = new MemoryStream(new byte[Expected.Length]);
        RoundTrip(); // the first call may allocate while the runtime sets things up

        var before = GC.GetAllocatedBytesForCurrentThread();
        var matches = true;
        for (var i = 0; i < 100; i++)
            matches &= RoundTrip();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(matches);
        Assert.Equal(0, allocated);

        bool RoundTrip()
        {
            stream.Position = 0;
            WriteAll(stream);
            stream.Position = 0;
            return ReadAllMatches(stream);
        }
    }

    [Fact]
    public async Task NullStream_ThrowsArgumentNullExceptionNamingTheStream()
    {
        const Stream? none = null;
        var token = TestContext.Current.CancellationToken;

        Action[] calls =
        [
            () => none!.WriteBool(true), () => none!.WriteShort(1), () => none!.WriteUShort(1), () => none!.WriteInt(1),
            () => none!.WriteUInt(1), () => none!.WriteLong(1), () => none!.WriteULong(1), () => none!.WriteFloat(1),
            () => none!.WriteDouble(1), () => none!.ReadBool(), () => none!.ReadShort(), () => none!.ReadUShort(),
            () => none!.ReadInt(), () => none!.ReadUInt(), () => none!.ReadLong(), () => none!.ReadULong(),
            () => none!.ReadFloat(), () => none!.ReadDouble(), () => none!.ReadLengthValue(), () => none!.ReadTagLengthValue(),
        ];
        Func<Task>[] asyncCalls =
        [
            () => none!.WriteBoolAsync(true, token), () => none!.WriteShortAsync(1, token), () => none!.WriteUShortAsync(1, token),
            () => none!.WriteIntAsync(1, token), () => none!.WriteUIntAsync(1, token), () => none!.WriteLongAsync(1, token),
            () => none!.WriteULongAsync(1, token), () => none!.WriteFloatAsync(1, token), () => none!.WriteDoubleAsync(1, token),
            () => none!.ReadBoolAsync(token), () => none!.ReadShortAsync(token), () => none!.ReadUShortAsync(token),
            () => none!.ReadIntAsync(token), () => none!.ReadUIntAsync(token), () => none!.ReadLongAsync(token),
            () => none!.ReadULongAsync(token), () => none!.ReadFloatAsync(token), () => none!.ReadDoubleAsync(token),
            () => none!.ReadLengthValueAsync(cancellationToken: token), () => none!.ReadTagLengthValueAsync(cancellationToken: token),
        ];

        foreach (var call in calls)
            Assert.Equal("stream", Assert.Throws<ArgumentNullException>(call).ParamName);
        foreach (var call in asyncCalls)
            Assert.Equal("stream", (await Assert.ThrowsAsync<ArgumentNullException>(call)).ParamName);
    }

    // Network streams return what has arrived, not what was asked for.
    private sealed class OneByteAtATimeStream(byte[] content) : MemoryStream(content)
    {
        public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 1));
        public override int Read(Span<byte> buffer) => base.Read(buffer.IsEmpty ? buffer : buffer[..1]);
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, System.Threading.CancellationToken cancellationToken)
            => Task.FromResult(Read(buffer, offset, count));
    }
}
