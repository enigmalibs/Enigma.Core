using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Enigma.Core.Checksum;
using Enigma.Core.Hashing.Hash;
using Enigma.Core.Hashing.Hmac;
using Enigma.Core.Symmetric.BlockCiphers;
using Enigma.Core.Symmetric.StreamCiphers;
using Xunit;

namespace Enigma.Core.UnitTests.Api;

/// <summary>
/// The five factories select their algorithm with an enum, and the named methods are shorthands for it. The known-answer
/// tests of each category pin what the named methods compute, so showing that both agree covers the enum as well.
/// </summary>
public class EnumKeyedFactoryTests
{
    private const int BufferSize = 48;

    private static readonly byte[] Data = Enumerable.Range(0, 200).Select(i => (byte)i).ToArray();

    [Fact]
    public Task BlockCiphers_EveryAlgorithm_MatchesItsNamedMethod()
        => AssertNamedMethodsMatch(new BlockCipherServiceFactory(), (factory, algorithm, size) => factory.Create(algorithm, size),
            new Dictionary<BlockCipherAlgorithm, Func<IBlockCipherServiceFactory, int, IBlockCipherService>>
            {
                [BlockCipherAlgorithm.Aes] = (factory, size) => factory.CreateAesService(size),
                [BlockCipherAlgorithm.Des] = (factory, size) => factory.CreateDesService(size),
                [BlockCipherAlgorithm.TripleDes] = (factory, size) => factory.CreateTripleDesService(size),
                [BlockCipherAlgorithm.Blowfish] = (factory, size) => factory.CreateBlowfishService(size),
                [BlockCipherAlgorithm.Twofish] = (factory, size) => factory.CreateTwofishService(size),
                [BlockCipherAlgorithm.Serpent] = (factory, size) => factory.CreateSerpentService(size),
                [BlockCipherAlgorithm.Camellia] = (factory, size) => factory.CreateCamelliaService(size),
                [BlockCipherAlgorithm.Cast128] = (factory, size) => factory.CreateCast128Service(size),
                [BlockCipherAlgorithm.Idea] = (factory, size) => factory.CreateIdeaService(size),
                [BlockCipherAlgorithm.Seed] = (factory, size) => factory.CreateSeedService(size),
                [BlockCipherAlgorithm.Aria] = (factory, size) => factory.CreateAriaService(size),
                [BlockCipherAlgorithm.Sm4] = (factory, size) => factory.CreateSm4Service(size),
            },
            async (algorithm, service, progress) =>
            {
                var key = Data[..(algorithm switch { BlockCipherAlgorithm.Des => 8, BlockCipherAlgorithm.TripleDes => 24, _ => 16 })];
                var output = new MemoryStream();
                await service.EncryptAsync(new MemoryStream(Data), output, key, null, BlockCipherMode.Ecb, progress: progress,
                    cancellationToken: TestContext.Current.CancellationToken);
                return output.ToArray();
            });

    [Fact]
    public Task StreamCiphers_EveryAlgorithm_MatchesItsNamedMethod()
        => AssertNamedMethodsMatch(new StreamCipherServiceFactory(), (factory, algorithm, size) => factory.Create(algorithm, size),
            new Dictionary<StreamCipherAlgorithm, Func<IStreamCipherServiceFactory, int, IStreamCipherService>>
            {
                [StreamCipherAlgorithm.ChaCha7539] = (factory, size) => factory.CreateChaCha7539Service(size),
                [StreamCipherAlgorithm.ChaCha20] = (factory, size) => factory.CreateChaCha20Service(size),
                [StreamCipherAlgorithm.Salsa20] = (factory, size) => factory.CreateSalsa20Service(size),
            },
            async (algorithm, service, progress) =>
            {
                var output = new MemoryStream();
                await service.EncryptAsync(new MemoryStream(Data), output, Data[..32],
                    Data[..(algorithm == StreamCipherAlgorithm.ChaCha7539 ? 12 : 8)], progress, TestContext.Current.CancellationToken);
                return output.ToArray();
            });

    [Fact]
    public Task Hashes_EveryAlgorithm_MatchesItsNamedMethod()
        => AssertNamedMethodsMatch(new HashServiceFactory(), (factory, algorithm, size) => factory.Create(algorithm, size),
            new Dictionary<DigestAlgorithm, Func<IHashServiceFactory, int, IHashService>>
            {
                [DigestAlgorithm.Sha256] = (factory, size) => factory.CreateSha256Service(size),
                [DigestAlgorithm.Sha512] = (factory, size) => factory.CreateSha512Service(size),
                [DigestAlgorithm.Sha3_224] = (factory, size) => factory.CreateSha3Service(224, size),
                [DigestAlgorithm.Sha3_256] = (factory, size) => factory.CreateSha3Service(bufferSize: size),
                [DigestAlgorithm.Sha3_384] = (factory, size) => factory.CreateSha3Service(384, size),
                [DigestAlgorithm.Sha3_512] = (factory, size) => factory.CreateSha3Service(512, size),
                [DigestAlgorithm.Sha1] = (factory, size) => factory.CreateSha1Service(size),
                [DigestAlgorithm.Md5] = (factory, size) => factory.CreateMd5Service(size),
            },
            (_, service, progress) => service.ComputeHashAsync(new MemoryStream(Data), progress, TestContext.Current.CancellationToken));

    [Fact]
    public Task Hmacs_EveryAlgorithm_MatchesItsNamedMethod()
        => AssertNamedMethodsMatch(new HmacServiceFactory(), (factory, algorithm, size) => factory.Create(algorithm, size),
            new Dictionary<HmacAlgorithm, Func<IHmacServiceFactory, int, IHmacService>>
            {
                [HmacAlgorithm.Sha256] = (factory, size) => factory.CreateHmacSha256Service(size),
                [HmacAlgorithm.Sha512] = (factory, size) => factory.CreateHmacSha512Service(size),
                [HmacAlgorithm.Sha1] = (factory, size) => factory.CreateHmacSha1Service(size),
            },
            (_, service, progress) => service.ComputeHmacAsync(new MemoryStream(Data), Data[..16], progress,
                TestContext.Current.CancellationToken));

    [Fact]
    public Task Checksums_EveryAlgorithm_MatchesItsNamedMethod()
        => AssertNamedMethodsMatch(new ChecksumServiceFactory(), (factory, algorithm, size) => factory.Create(algorithm, size),
            new Dictionary<ChecksumAlgorithm, Func<IChecksumServiceFactory, int, IChecksumService>>
            {
                [ChecksumAlgorithm.Crc16Arc] = (factory, size) => factory.CreateCrc16ArcService(size),
                [ChecksumAlgorithm.Crc16CcittFalse] = (factory, size) => factory.CreateCrc16CcittFalseService(size),
                [ChecksumAlgorithm.Crc16Xmodem] = (factory, size) => factory.CreateCrc16XmodemService(size),
                [ChecksumAlgorithm.Crc16Modbus] = (factory, size) => factory.CreateCrc16ModbusService(size),
                [ChecksumAlgorithm.Crc16Kermit] = (factory, size) => factory.CreateCrc16KermitService(size),
                [ChecksumAlgorithm.Crc32IsoHdlc] = (factory, size) => factory.CreateCrc32IsoHdlcService(size),
                [ChecksumAlgorithm.Crc32C] = (factory, size) => factory.CreateCrc32CService(size),
            },
            (_, service, progress) => service.ComputeChecksumAsync(new MemoryStream(Data), progress,
                TestContext.Current.CancellationToken));

    private static async Task AssertNamedMethodsMatch<TFactory, TAlgorithm, TService>(
        TFactory factory,
        Func<TFactory, TAlgorithm, int, TService> create,
        Dictionary<TAlgorithm, Func<TFactory, int, TService>> named,
        Func<TAlgorithm, TService, IProgress<int>, Task<byte[]>> run)
        where TAlgorithm : struct, Enum
    {
        // A value added to the enum without a named method here fails, so nobody can forget to cover it.
        Assert.Equal(Enum.GetValues<TAlgorithm>().Order(), named.Keys.Order());

        var outputs = new List<string>();
        foreach (var (algorithm, createNamed) in named)
        {
            var expected = await Run(createNamed(factory, BufferSize), algorithm);
            var actual = await Run(create(factory, algorithm, BufferSize), algorithm);

            Assert.Equal(expected, actual);
            outputs.Add(actual.Output);
        }

        // Two values bound to the same algorithm would agree with each other.
        Assert.Equal(outputs.Count, outputs.Distinct().Count());

        var undefined = (TAlgorithm)Enum.ToObject(typeof(TAlgorithm), named.Count);
        Assert.Equal("algorithm", Assert.Throws<ArgumentOutOfRangeException>(() => create(factory, undefined, BufferSize)).ParamName);

        // The first report tells the buffer size: both ways of creating a service must hand it over.
        async Task<(string Output, int FirstReport)> Run(TService service, TAlgorithm algorithm)
        {
            var progress = new FirstReport();
            var output = Convert.ToHexString(await run(algorithm, service, progress));
            Assert.Equal(BufferSize, progress.Value);
            return (output, progress.Value);
        }
    }

    private sealed class FirstReport : IProgress<int>
    {
        public int Value { get; private set; }

        public void Report(int value)
        {
            if (Value == 0) Value = value;
        }
    }
}
