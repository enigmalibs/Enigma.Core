using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Bytes stream extensions
/// </summary>
public static class StreamExtensionsBytes
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        // Note: sync WriteByte(byte)/ReadByte() are intentionally NOT provided here — System.IO.Stream
        // already exposes instance methods with those names, which win overload resolution and shadow
        // any extension of the same shape. The async variants below have no such built-in counterpart.

        /// <summary>
        /// Asynchronously write byte value
        /// </summary>
        /// <param name="value">Byte value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task WriteByteAsync(byte value, CancellationToken cancellationToken = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));

            await stream.WriteAsync([value], 0, 1, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Asynchronously read byte value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Byte value</returns>
        /// <exception cref="IOException">The stream ended before all the bytes were read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<byte> ReadByteAsync(CancellationToken cancellationToken = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));

            var buffer = new byte[sizeof(byte)];
            await StreamReadHelpers.ReadExactAsync(stream, buffer, 0, sizeof(byte), cancellationToken).ConfigureAwait(false);
            return buffer[0];
        }

        /// <summary>
        /// Write bytes
        /// </summary>
        /// <param name="bytes">Bytes</param>
        /// <exception cref="ArgumentNullException">The stream or <paramref name="bytes"/> is <see langword="null"/>.</exception>
        public void WriteBytes(byte[] bytes)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (bytes is null) throw new ArgumentNullException(nameof(bytes));

            stream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        /// Asynchronously write bytes
        /// </summary>
        /// <param name="bytes">Bytes</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream or <paramref name="bytes"/> is <see langword="null"/>.</exception>
        public async Task WriteBytesAsync(byte[] bytes, CancellationToken cancellationToken = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (bytes is null) throw new ArgumentNullException(nameof(bytes));

            await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Read bytes
        /// </summary>
        /// <param name="count">Number of bytes to read</param>
        /// <returns>Bytes</returns>
        /// <exception cref="IOException">The stream ended before all the bytes were read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
        public byte[] ReadBytes(int count)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), count, "The count must not be negative.");

            var buffer = new byte[count];
            StreamReadHelpers.ReadExact(stream, buffer, 0, count);
            return buffer;
        }

        /// <summary>
        /// Asynchronously read bytes
        /// </summary>
        /// <param name="count">Number of bytes to read</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Bytes</returns>
        /// <exception cref="IOException">The stream ended before all the bytes were read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
        public async Task<byte[]> ReadBytesAsync(int count, CancellationToken cancellationToken = default)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), count, "The count must not be negative.");

            var buffer = new byte[count];
            await StreamReadHelpers.ReadExactAsync(stream, buffer, 0, count, cancellationToken).ConfigureAwait(false);
            return buffer;
        }
    }
}
