using System;
using Enigma.Core.Internal;

namespace Enigma.Core.Utils;

/// <summary>
/// Utility class for random data generation
/// </summary>
public static class RandomUtils
{
    /// <summary>
    /// Generate random bytes
    /// </summary>
    /// <param name="size">Number of bytes to generate</param>
    /// <returns>Random bytes</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="size"/> is less than or equal to zero</exception>
    public static byte[] GenerateRandomBytes(int size)
    {
        if (size <= 0) throw new ArgumentException("Size must be greater than zero.", nameof(size));

        var bytes = new byte[size];
        SecureRandomProvider.Shared.NextBytes(bytes);
        return bytes;
    }
}
