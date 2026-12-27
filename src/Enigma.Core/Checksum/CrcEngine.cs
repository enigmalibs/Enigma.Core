using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Checksum;

/// <summary>
/// Everything a CRC service does, whatever the width: <see cref="Crc16Service"/> and <see cref="Crc32Service"/> only
/// give it a public type each.
/// </summary>
internal sealed class CrcEngine
{
    private readonly CrcTable _table;
    private readonly int _bufferSize;

    internal CrcEngine(CrcParameters parameters, int bufferSize)
    {
        // A non-positive buffer would make the read loop terminate before consuming the stream, so
        // the service would silently return the checksum of the empty message. Reject it at creation.
        if (bufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(bufferSize), bufferSize, "Buffer size must be positive.");

        _table = CrcTable.For(parameters);
        _bufferSize = bufferSize;
        ChecksumSize = parameters.Width / 8;
    }

    internal int ChecksumSize { get; }

    internal byte[] ComputeChecksum(byte[] data) => ToBigEndian(ComputeChecksumValue(data));

    internal uint ComputeChecksumValue(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));

        return _table.Compute(data);
    }

    internal async Task<byte[]> ComputeChecksumAsync(Stream input, IProgress<int>? progress, CancellationToken cancellationToken)
        => ToBigEndian(await ComputeChecksumValueAsync(input, progress, cancellationToken).ConfigureAwait(false));

    internal Task<uint> ComputeChecksumValueAsync(Stream input, IProgress<int>? progress, CancellationToken cancellationToken)
    {
        if (input is null) throw new ArgumentNullException(nameof(input));

        return _table.ComputeAsync(input, _bufferSize, progress, cancellationToken);
    }

    private byte[] ToBigEndian(uint value)
    {
        var bytes = new byte[ChecksumSize];
        for (var i = bytes.Length - 1; i >= 0; i--, value >>= 8)
            bytes[i] = (byte)value;

        return bytes;
    }
}
