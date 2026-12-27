namespace Enigma.Core.Checksum;

/// <summary>
/// CRC variants supported by <see cref="IChecksumServiceFactory"/>. The parameters and other names of each are documented on the
/// matching method of <see cref="ChecksumServiceFactoryExtensions"/>.
/// </summary>
public enum ChecksumAlgorithm
{
    /// <summary>CRC-16/ARC.</summary>
    Crc16Arc,

    /// <summary>CRC-16/IBM-3740, widely published as "CRC-16/CCITT-FALSE".</summary>
    Crc16CcittFalse,

    /// <summary>CRC-16/XMODEM.</summary>
    Crc16Xmodem,

    /// <summary>CRC-16/MODBUS.</summary>
    Crc16Modbus,

    /// <summary>CRC-16/KERMIT.</summary>
    Crc16Kermit,

    /// <summary>CRC-32/ISO-HDLC: the CRC-32 of zip, gzip, PNG and Ethernet.</summary>
    Crc32IsoHdlc,

    /// <summary>CRC-32C (Castagnoli).</summary>
    Crc32C,
}
