using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Extensions;

/// <summary>
/// Float stream extensions
/// </summary>
public static class StreamExtensionsFloat
{
    /// <summary>
    /// Stream extensions
    /// </summary>
    /// <param name="stream">Stream</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Write float value
        /// </summary>
        /// <param name="value">Value</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public void WriteFloat(float value)
            => LittleEndianStream.Write(stream, FloatBits.ToBits(value), sizeof(float));

        /// <summary>
        /// Asynchronously write float value
        /// </summary>
        /// <param name="value">Value</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public Task WriteFloatAsync(float value, CancellationToken cancellationToken = default)
            => LittleEndianStream.WriteAsync(stream, FloatBits.ToBits(value), sizeof(float), cancellationToken);

        /// <summary>
        /// Read float value
        /// </summary>
        /// <returns>Float value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public float ReadFloat()
            => FloatBits.ToFloat((uint)LittleEndianStream.Read(stream, sizeof(float)));

        /// <summary>
        /// Asynchronously read float value
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Float value</returns>
        /// <exception cref="IOException">The stream ended before the whole value was read.</exception>
        /// <exception cref="ArgumentNullException">The stream is <see langword="null"/>.</exception>
        public async Task<float> ReadFloatAsync(CancellationToken cancellationToken = default)
            => FloatBits.ToFloat((uint)await LittleEndianStream.ReadAsync(stream, sizeof(float), cancellationToken).ConfigureAwait(false));
    }

    // Reinterprets the bits of a float. BitConverter does it for double on both targets, but for float only on net10.0.
    [StructLayout(LayoutKind.Explicit)]
    private struct FloatBits
    {
        [FieldOffset(0)] private float _value;
        [FieldOffset(0)] private uint _bits;

        internal static uint ToBits(float value) => new FloatBits { _value = value }._bits;
        internal static float ToFloat(uint bits) => new FloatBits { _bits = bits }._value;
    }
}
