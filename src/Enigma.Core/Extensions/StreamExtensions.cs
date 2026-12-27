using System.IO;

namespace Enigma.Core.Extensions;

/// <summary>
/// Typed read and write methods for <see cref="Stream"/>. Numbers are little-endian on every platform. The members are
/// split over one file per type.
/// </summary>
public static partial class StreamExtensions
{
    private const int DefaultMaxLength = 10 * 1024 * 1024; // 10 MB
}
