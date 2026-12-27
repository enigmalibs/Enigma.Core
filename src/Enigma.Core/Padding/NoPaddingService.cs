using System;

namespace Enigma.Core.Padding;

/// <summary>
/// A padding service that performs no padding: the result is a copy of the data. Corresponds to
/// <see cref="PaddingScheme.None"/>.
/// </summary>
/// <remarks>
/// The <c>blockSize</c> argument is accepted for interface symmetry but ignored: nothing is added or
/// removed, so callers are responsible for supplying block-aligned data. The result is always a new array, as with
/// the other services, so clearing it never clears the caller's own.
/// </remarks>
public sealed class NoPaddingService : IPaddingService
{
    /// <inheritdoc />
    public byte[] Pad(byte[] data, int blockSize)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        return (byte[])data.Clone();
    }

    /// <inheritdoc />
    public byte[] Unpad(byte[] data, int blockSize)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        return (byte[])data.Clone();
    }
}
