using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Core.Checksum;

/// <summary>
/// Computes a 32-bit CRC using the variant selected by the factory.
/// </summary>
/// <remarks>
/// <para>
/// Instances are created by <see cref="ChecksumServiceFactory"/> only; the variant is chosen there.
/// The lookup table is immutable and no per-call state is kept on the instance, so a single service
/// may be shared freely across threads.
/// </para>
/// <para>
/// See <see cref="IChecksumService"/>: a CRC detects accidental corruption only and must never be
/// used where integrity has to hold against an adversary.
/// </para>
/// </remarks>
public sealed class Crc32Service : IChecksumService
{
    private readonly CrcEngine _engine;

    // Internal so only the factory (same assembly) can construct a service; the CRC parameter set
    // never becomes part of the public API surface.
    internal Crc32Service(CrcParameters parameters, int bufferSize = CryptoDefaults.StreamBufferSize)
        => _engine = new CrcEngine(parameters, bufferSize);

    /// <inheritdoc />
    public int ChecksumSize => _engine.ChecksumSize;

    /// <inheritdoc />
    public byte[] ComputeChecksum(byte[] data) => _engine.ComputeChecksum(data);

    /// <inheritdoc />
    public uint ComputeChecksumValue(byte[] data) => _engine.ComputeChecksumValue(data);

    /// <inheritdoc />
    public Task<byte[]> ComputeChecksumAsync(
        Stream input,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
        => _engine.ComputeChecksumAsync(input, progress, cancellationToken);

    /// <inheritdoc />
    public Task<uint> ComputeChecksumValueAsync(
        Stream input,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
        => _engine.ComputeChecksumValueAsync(input, progress, cancellationToken);
}
