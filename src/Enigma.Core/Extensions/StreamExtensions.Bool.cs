using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Bool stream extensions
/// </summary>
public static class StreamExtensionsBool
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Write bool value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteBool(bool value)
            => LittleEndianStream.Write(stream, value ? 1UL : 0UL, sizeof(bool));

        /// <summary>
        /// Asynchronously write bool value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteBoolAsync(bool value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, value ? 1UL : 0UL, sizeof(bool), cancellationToken);

        /// <summary>
        /// Read bool value
        /// </summary>
        /// <returns>Bool value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public bool ReadBool()
            => LittleEndianStream.Read(stream, sizeof(bool)) != 0;

        /// <summary>
        /// Asynchronously read bool value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Bool value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<bool> ReadBoolAsync(CancellationToken cancellationToken = default)
            => await LittleEndianStream.ReadAsync(stream, sizeof(bool), cancellationToken).ConfigureAwait(false) != 0;
    }
}
