using System;
using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
#if NET
using ByteBuffer = System.Span<byte>;
#else
using ByteBuffer = byte[]; // netstandard2.0 has no Span; the buffers come from the array pool there
#endif

namespace Enigma.Core.Extensions;

/// <summary>
/// Reads and writes the low <c>size</c> bytes of an integer in little-endian order, whatever the machine's own order:
/// the one implementation behind every typed stream extension. No call allocates a buffer.
/// </summary>
internal static class LittleEndianStream
{
    private const int MaxSize = sizeof(ulong);

    internal static void Write(Stream stream, ulong value, int size)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));

#if NET
        Span<byte> buffer = stackalloc byte[MaxSize];
        Encode(value, buffer, size);
        stream.Write(buffer[..size]);
#else
        var buffer = ArrayPool<byte>.Shared.Rent(MaxSize);
        try
        {
            Encode(value, buffer, size);
            stream.Write(buffer, 0, size);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
        }
#endif
    }

    internal static async Task WriteAsync(Stream stream, ulong value, int size, CancellationToken cancellationToken)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));

        var buffer = ArrayPool<byte>.Shared.Rent(MaxSize);
        try
        {
            Encode(value, buffer, size);
            await stream.WriteAsync(buffer, 0, size, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
        }
    }

    /// <exception cref="IOException">The stream ended before <paramref name="size"/> bytes were read.</exception>
    internal static ulong Read(Stream stream, int size)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));

#if NET
        Span<byte> buffer = stackalloc byte[MaxSize];
        StreamReadHelpers.ReadExact(stream, buffer[..size]);
        return Decode(buffer, size);
#else
        var buffer = ArrayPool<byte>.Shared.Rent(MaxSize);
        try
        {
            StreamReadHelpers.ReadExact(stream, buffer, 0, size);
            return Decode(buffer, size);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
        }
#endif
    }

    /// <exception cref="IOException">The stream ended before <paramref name="size"/> bytes were read.</exception>
    internal static async Task<ulong> ReadAsync(Stream stream, int size, CancellationToken cancellationToken)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));

        var buffer = ArrayPool<byte>.Shared.Rent(MaxSize);
        try
        {
            await StreamReadHelpers.ReadExactAsync(stream, buffer, 0, size, cancellationToken).ConfigureAwait(false);
            return Decode(buffer, size);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
        }
    }

    private static void Encode(ulong value, ByteBuffer buffer, int size)
    {
        for (var i = 0; i < size; i++)
            buffer[i] = (byte)(value >> (8 * i));
    }

    private static ulong Decode(ByteBuffer buffer, int size)
    {
        var value = 0UL;
        for (var i = 0; i < size; i++)
            value |= (ulong)buffer[i] << (8 * i);

        return value;
    }
}
