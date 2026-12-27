using System.Linq;
using System.Security.Cryptography;
using Enigma.Core.Padding;
using Xunit;

namespace Enigma.Core.UnitTests.Padding;

public class PaddingServiceFactoryTests
{
    private readonly IPaddingServiceFactory _factory = new PaddingServiceFactory();

    [Fact]
    public void CreateNoPaddingService_ReturnsPassThroughService()
    {
        var service = _factory.CreateNoPaddingService();

        Assert.IsType<NoPaddingService>(service);

        // No-padding leaves the content untouched on both Pad and Unpad, regardless of block size.
        var data = new byte[] { 1, 2, 3, 4, 5 };
        Assert.Equal(data, service.Pad(data, 16));
        Assert.Equal(data, service.Unpad(data, 16));
    }

    // Callers clear buffers that held plaintext. The result must be theirs alone, whatever the scheme.
    [Fact]
    public void NoPaddingService_ClearingTheResult_LeavesTheInputUntouched()
    {
        var service = _factory.CreateNoPaddingService();
        var data = new byte[] { 1, 2, 3, 4, 5 };

        System.Array.Clear(service.Pad(data, 16));
        System.Array.Clear(service.Unpad(data, 16));

        Assert.Equal([1, 2, 3, 4, 5], data);
    }

    [Theory]
    [InlineData(PaddingScheme.Pkcs7)]
    [InlineData(PaddingScheme.Iso7816)]
    [InlineData(PaddingScheme.Iso10126)]
    [InlineData(PaddingScheme.X923)]
    public void CreateSchemeService_RoundTrips(PaddingScheme scheme)
    {
        var service = Create(scheme);
        var data = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF, 0x01 };

        var padded = service.Pad(data, 16);
        var unpadded = service.Unpad(padded, 16);

        Assert.Equal(16, padded.Length);
        Assert.Equal(data, unpadded);
    }

    [Fact]
    public void Create_ReturnsFreshInstancePerCall()
    {
        Assert.NotSame(_factory.CreateNoPaddingService(), _factory.CreateNoPaddingService());
        Assert.NotSame(_factory.CreatePkcs7Service(), _factory.CreatePkcs7Service());
        Assert.NotSame(_factory.CreateIso7816Service(), _factory.CreateIso7816Service());
        Assert.NotSame(_factory.CreateIso10126Service(), _factory.CreateIso10126Service());
        Assert.NotSame(_factory.CreateX923Service(), _factory.CreateX923Service());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(256)]
    public void Pad_InvalidBlockSize_Throws(int blockSize)
    {
        var service = _factory.CreatePkcs7Service();

        Assert.Throws<System.ArgumentException>(() => service.Pad(new byte[] { 1 }, blockSize));
    }

    [Fact]
    public void Unpad_NonBlockAlignedLength_Throws()
    {
        var service = _factory.CreatePkcs7Service();

        // 17 bytes is not a whole number of 16-byte blocks.
        Assert.Equal("data", Assert.Throws<System.ArgumentException>(() => service.Unpad(new byte[17], 16)).ParamName);
    }

    // The last block of every case is 0x55 filler ending with the listed bytes.
    [Theory]
    [InlineData(PaddingScheme.Pkcs7, new byte[] { 0x00 })]          // a count of zero
    [InlineData(PaddingScheme.Pkcs7, new byte[] { 0x11 })]          // longer than the data
    [InlineData(PaddingScheme.Pkcs7, new byte[] { 0x07, 0x02 })]    // bytes that disagree with the count
    [InlineData(PaddingScheme.Iso7816, new byte[] { 0x00, 0x00 })]  // no 0x80 marker before the zeros
    [InlineData(PaddingScheme.Iso7816, new byte[] { 0x55 })]
    [InlineData(PaddingScheme.Iso10126, new byte[] { 0x00 })]
    [InlineData(PaddingScheme.Iso10126, new byte[] { 0x11 })]
    [InlineData(PaddingScheme.X923, new byte[] { 0x00 })]
    [InlineData(PaddingScheme.X923, new byte[] { 0x11 })]
    public void Unpad_CorruptPadding_ThrowsCryptographicException(PaddingScheme scheme, byte[] tail)
        => Assert.Throws<CryptographicException>(() => Create(scheme).Unpad(Block(16, tail), 16));

    // Two blocks of data whose last byte claims 17 bytes of padding: it fits in the data, but not in one block.
    [Theory]
    [InlineData(PaddingScheme.Pkcs7)]
    [InlineData(PaddingScheme.Iso10126)]
    [InlineData(PaddingScheme.X923)]
    public void Unpad_PaddingLongerThanOneBlock_ThrowsCryptographicException(PaddingScheme scheme)
        => Assert.Throws<CryptographicException>(
            () => Create(scheme).Unpad(Block(32, Enumerable.Repeat((byte)17, 17).ToArray()), 16));

    private static byte[] Block(int length, byte[] tail)
        => [.. Enumerable.Repeat((byte)0x55, length - tail.Length), .. tail];

    private IPaddingService Create(PaddingScheme scheme) => scheme switch
    {
        PaddingScheme.Pkcs7 => _factory.CreatePkcs7Service(),
        PaddingScheme.Iso7816 => _factory.CreateIso7816Service(),
        PaddingScheme.Iso10126 => _factory.CreateIso10126Service(),
        PaddingScheme.X923 => _factory.CreateX923Service(),
        _ => _factory.CreateNoPaddingService(),
    };
}
