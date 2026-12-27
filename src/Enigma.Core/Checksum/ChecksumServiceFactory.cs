using System;

namespace Enigma.Core.Checksum;

/// <summary>
/// Default <see cref="IChecksumServiceFactory"/> implementation. Selects the CRC variant and hands a
/// configured <see cref="Crc16Service"/> or <see cref="Crc32Service"/> back as an
/// <see cref="IChecksumService"/>. Each call returns a fresh service instance.
/// </summary>
public sealed class ChecksumServiceFactory : IChecksumServiceFactory
{
    /// <inheritdoc />
    public IChecksumService Create(ChecksumAlgorithm algorithm, int bufferSize = CryptoDefaults.StreamBufferSize) => algorithm switch
    {
        ChecksumAlgorithm.Crc16Arc => new Crc16Service(CrcParameters.Crc16Arc, bufferSize),
        ChecksumAlgorithm.Crc16CcittFalse => new Crc16Service(CrcParameters.Crc16CcittFalse, bufferSize),
        ChecksumAlgorithm.Crc16Xmodem => new Crc16Service(CrcParameters.Crc16Xmodem, bufferSize),
        ChecksumAlgorithm.Crc16Modbus => new Crc16Service(CrcParameters.Crc16Modbus, bufferSize),
        ChecksumAlgorithm.Crc16Kermit => new Crc16Service(CrcParameters.Crc16Kermit, bufferSize),
        ChecksumAlgorithm.Crc32IsoHdlc => new Crc32Service(CrcParameters.Crc32IsoHdlc, bufferSize),
        ChecksumAlgorithm.Crc32C => new Crc32Service(CrcParameters.Crc32C, bufferSize),
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unsupported checksum algorithm."),
    };
}
