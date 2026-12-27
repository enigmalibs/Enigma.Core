using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Int16 stream extensions
/// </summary>
public static class StreamExtensionsInt16
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Write Int16 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteShort(short value)
            => LittleEndianStream.Write(stream, (ushort)value, sizeof(short));

        /// <summary>
        /// Asynchronously write Int16 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteShortAsync(short value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, (ushort)value, sizeof(short), cancellationToken);

        /// <summary>
        /// Read Int16 value
        /// </summary>
        /// <returns>Int16 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public short ReadShort()
            => (short)LittleEndianStream.Read(stream, sizeof(short));

        /// <summary>
        /// Asynchronously read Int16 value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Int16 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<short> ReadShortAsync(CancellationToken cancellationToken = default)
            => (short)await LittleEndianStream.ReadAsync(stream, sizeof(short), cancellationToken).ConfigureAwait(false);

        /// <summary>
        /// Write unsigned Int16 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteUShort(ushort value)
            => LittleEndianStream.Write(stream, value, sizeof(ushort));

        /// <summary>
        /// Asynchronously write unsigned Int16 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteUShortAsync(ushort value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, value, sizeof(ushort), cancellationToken);

        /// <summary>
        /// Read unsigned Int16 value
        /// </summary>
        /// <returns>Unsigned Int16 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public ushort ReadUShort()
            => (ushort)LittleEndianStream.Read(stream, sizeof(ushort));

        /// <summary>
        /// Asynchronously read unsigned Int16 value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Unsigned Int16 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<ushort> ReadUShortAsync(CancellationToken cancellationToken = default)
            => (ushort)await LittleEndianStream.ReadAsync(stream, sizeof(ushort), cancellationToken).ConfigureAwait(false);
    }
}
