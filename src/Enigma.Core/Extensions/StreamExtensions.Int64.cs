using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Int64 stream extensions
/// </summary>
public static class StreamExtensionsInt64
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Write Int64 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteLong(long value)
            => LittleEndianStream.Write(stream, (ulong)value, sizeof(long));

        /// <summary>
        /// Asynchronously write Int64 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteLongAsync(long value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, (ulong)value, sizeof(long), cancellationToken);

        /// <summary>
        /// Read Int64 value
        /// </summary>
        /// <returns>Int64 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public long ReadLong()
            => (long)LittleEndianStream.Read(stream, sizeof(long));

        /// <summary>
        /// Asynchronously read Int64 value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Int64 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<long> ReadLongAsync(CancellationToken cancellationToken = default)
            => (long)await LittleEndianStream.ReadAsync(stream, sizeof(long), cancellationToken).ConfigureAwait(false);

        /// <summary>
        /// Write unsigned Int64 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteULong(ulong value)
            => LittleEndianStream.Write(stream, value, sizeof(ulong));

        /// <summary>
        /// Asynchronously write unsigned Int64 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteULongAsync(ulong value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, value, sizeof(ulong), cancellationToken);

        /// <summary>
        /// Read unsigned Int64 value
        /// </summary>
        /// <returns>Unsigned Int64 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public ulong ReadULong()
            => LittleEndianStream.Read(stream, sizeof(ulong));

        /// <summary>
        /// Asynchronously read unsigned Int64 value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Unsigned Int64 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task<ulong> ReadULongAsync(CancellationToken cancellationToken = default)
            => LittleEndianStream.ReadAsync(stream, sizeof(ulong), cancellationToken);
    }
}
