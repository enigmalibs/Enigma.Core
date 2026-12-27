using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Int32 stream extensions
/// </summary>
public static class StreamExtensionsInt32
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Write Int32 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteInt(int value)
            => LittleEndianStream.Write(stream, (uint)value, sizeof(int));

        /// <summary>
        /// Asynchronously write Int32 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteIntAsync(int value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, (uint)value, sizeof(int), cancellationToken);

        /// <summary>
        /// Read Int32 value
        /// </summary>
        /// <returns>Int32 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public int ReadInt()
            => (int)LittleEndianStream.Read(stream, sizeof(int));

        /// <summary>
        /// Asynchronously read Int32 value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Int32 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<int> ReadIntAsync(CancellationToken cancellationToken = default)
            => (int)await LittleEndianStream.ReadAsync(stream, sizeof(int), cancellationToken).ConfigureAwait(false);

        /// <summary>
        /// Write unsigned Int32 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteUInt(uint value)
            => LittleEndianStream.Write(stream, value, sizeof(uint));

        /// <summary>
        /// Asynchronously write unsigned Int32 value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteUIntAsync(uint value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, value, sizeof(uint), cancellationToken);

        /// <summary>
        /// Read unsigned Int32 value
        /// </summary>
        /// <returns>Unsigned Int32 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public uint ReadUInt()
            => (uint)LittleEndianStream.Read(stream, sizeof(uint));

        /// <summary>
        /// Asynchronously read unsigned Int32 value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Unsigned Int32 value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<uint> ReadUIntAsync(CancellationToken cancellationToken = default)
            => (uint)await LittleEndianStream.ReadAsync(stream, sizeof(uint), cancellationToken).ConfigureAwait(false);
    }
}
