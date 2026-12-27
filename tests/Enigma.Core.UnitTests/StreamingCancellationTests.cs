using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Core.Checksum;
using Enigma.Core.Hashing.Hash;
using Enigma.Core.Hashing.Hmac;
using Enigma.Core.Symmetric.BlockCiphers;
using Enigma.Core.Symmetric.StreamCiphers;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests;

/// <summary>
/// Cancellation in the middle of a stream, for every streaming service. The token is cancelled from the progress
/// callback, so the moment is exact, and the streams ignore it, so only the service's own check can stop the loop.
/// </summary>
public class StreamingCancellationTests
{
    private const int BufferSize = 64;

    private static readonly byte[] Key = new byte[32];
    private static readonly byte[] Nonce = new byte[8];
    private static readonly byte[] Iv = new byte[16];

    [Theory]
    [InlineData("block encrypt")]
    [InlineData("block decrypt")]
    [InlineData("stream encrypt")]
    [InlineData("stream decrypt")]
    [InlineData("hash")]
    [InlineData("hmac")]
    [InlineData("checksum")]
    [InlineData("checksum value")]
    public async Task CancelledAfterTheFirstBuffer_StopsBeforeTheSecond(string operation)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var reports = 0;
        var progress = new SyncProgress<int>(_ =>
        {
            reports++;
            cts.Cancel();
        });

        using var input = new TokenIgnoringStream(new byte[BufferSize * 4]);
        using var output = new TokenIgnoringStream();

        await Assert.ThrowsAsync<OperationCanceledException>(() => Run(operation, input, output, progress, cts.Token));

        Assert.Equal(1, reports);
    }

    private static Task Run(string operation, Stream input, Stream output, IProgress<int> progress, CancellationToken token)
        => operation switch
        {
            "block encrypt" => new BlockCipherServiceFactory().CreateAesService(BufferSize)
                .EncryptAsync(input, output, Key, Iv, BlockCipherMode.Cbc, progress: progress, cancellationToken: token),
            "block decrypt" => new BlockCipherServiceFactory().CreateAesService(BufferSize)
                .DecryptAsync(input, output, Key, Iv, BlockCipherMode.Cbc, progress: progress, cancellationToken: token),
            "stream encrypt" => new StreamCipherServiceFactory().CreateChaCha20Service(BufferSize)
                .EncryptAsync(input, output, Key, Nonce, progress, token),
            "stream decrypt" => new StreamCipherServiceFactory().CreateChaCha20Service(BufferSize)
                .DecryptAsync(input, output, Key, Nonce, progress, token),
            "hash" => new HashServiceFactory().CreateSha256Service(BufferSize).ComputeHashAsync(input, progress, token),
            "hmac" => new HmacServiceFactory().CreateHmacSha256Service(BufferSize).ComputeHmacAsync(input, Key, progress, token),
            "checksum" => new ChecksumServiceFactory().CreateCrc32IsoHdlcService(BufferSize)
                .ComputeChecksumAsync(input, progress, token),
            "checksum value" => new ChecksumServiceFactory().CreateCrc16ArcService(BufferSize)
                .ComputeChecksumValueAsync(input, progress, token),
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown operation."),
        };
}
