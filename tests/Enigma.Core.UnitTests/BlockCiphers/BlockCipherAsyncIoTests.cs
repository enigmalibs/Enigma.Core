using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Core.Symmetric.BlockCiphers;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.BlockCiphers;

/// <summary>
/// The service performs asynchronous I/O only on the caller's streams, and its last flush covers the final block.
/// </summary>
public class BlockCipherAsyncIoTests
{
    private const int BufferSize = 64;

    private static readonly byte[] Key = new byte[16];
    private static readonly byte[] Iv = new byte[16];

    private static IBlockCipherService Service() => new BlockCipherServiceFactory().CreateAesService(BufferSize);

    // Lengths: nothing, less than a block, exactly one buffer, and several buffers with a partial block.
    [Theory]
    [InlineData(BlockCipherMode.Ecb, 0)]
    [InlineData(BlockCipherMode.Ecb, 5)]
    [InlineData(BlockCipherMode.Ecb, BufferSize)]
    [InlineData(BlockCipherMode.Ecb, BufferSize * 3 + 7)]
    [InlineData(BlockCipherMode.Cbc, 0)]
    [InlineData(BlockCipherMode.Cbc, 5)]
    [InlineData(BlockCipherMode.Cbc, BufferSize)]
    [InlineData(BlockCipherMode.Cbc, BufferSize * 3 + 7)]
    [InlineData(BlockCipherMode.Ctr, 0)]
    [InlineData(BlockCipherMode.Ctr, 5)]
    [InlineData(BlockCipherMode.Ctr, BufferSize)]
    [InlineData(BlockCipherMode.Ctr, BufferSize * 3 + 7)]
    [InlineData(BlockCipherMode.Gcm, 0)]
    [InlineData(BlockCipherMode.Gcm, 5)]
    [InlineData(BlockCipherMode.Gcm, BufferSize)]
    [InlineData(BlockCipherMode.Gcm, BufferSize * 3 + 7)]
    public async Task AsyncOnlyStreams_RoundTripAndEndFlushed(BlockCipherMode mode, int length)
    {
        var token = TestContext.Current.CancellationToken;
        var data = Enumerable.Range(0, length).Select(i => (byte)i).ToArray();

        var encrypted = new AsyncOnlyStream();
        await Service().EncryptAsync(new AsyncOnlyStream(data), encrypted, Key, Iv, mode, cancellationToken: token);

        var decrypted = new AsyncOnlyStream();
        await Service().DecryptAsync(new AsyncOnlyStream(encrypted.ToArray()), decrypted, Key, Iv, mode, cancellationToken: token);

        Assert.Equal(data, decrypted.ToArray());
        Assert.True(encrypted.EndsFlushed, "encryption must flush after writing the final block");
        Assert.True(decrypted.EndsFlushed, "decryption must flush after writing the final block");
    }

    // The final block makes a truncated ciphertext look complete, so a cancelled encryption must not write one.
    [Theory]
    [InlineData(BlockCipherMode.Cbc)]
    [InlineData(BlockCipherMode.Gcm)]
    public async Task Encrypt_CancelledMidway_WritesNoFinalBlock(BlockCipherMode mode)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var output = new AsyncOnlyStream { OnWritten = cts.Cancel };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service().EncryptAsync(
            new AsyncOnlyStream(new byte[BufferSize * 4]), output, Key, Iv, mode, cancellationToken: cts.Token));

        var written = output.ToArray();
        Assert.InRange(written.Length, 1, BufferSize);

        var complete = new MemoryStream();
        await Service().EncryptAsync(new MemoryStream(new byte[BufferSize * 4]), complete, Key, Iv, mode,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(complete.ToArray().Take(written.Length), written);
    }
}
