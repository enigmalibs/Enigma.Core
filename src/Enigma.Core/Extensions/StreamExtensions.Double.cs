using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Double stream extensions
/// </summary>
public static class StreamExtensionsDouble
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Write double
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteDouble(double value)
            => LittleEndianStream.Write(stream, (ulong)BitConverter.DoubleToInt64Bits(value), sizeof(double));

        /// <summary>
        /// Asynchronously write double
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteDoubleAsync(double value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, (ulong)BitConverter.DoubleToInt64Bits(value), sizeof(double), cancellationToken);

        /// <summary>
        /// Read double value
        /// </summary>
        /// <returns>Double value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public double ReadDouble()
            => BitConverter.Int64BitsToDouble((long)LittleEndianStream.Read(stream, sizeof(double)));

        /// <summary>
        /// Asynchronously read double value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Double value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<double> ReadDoubleAsync(CancellationToken cancellationToken = default)
            => BitConverter.Int64BitsToDouble((long)await LittleEndianStream.ReadAsync(stream, sizeof(double), cancellationToken).ConfigureAwait(false));
    }
}
