using System;
using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Org.BouncyCastle.Crypto;

namespace Enigma.Core.Symmetric;

/// <summary>
/// Runs an initialized cipher over a pair of caller-owned streams, with asynchronous I/O only: BouncyCastle's own
/// <c>CipherStream</c> has no asynchronous path and writes the last block when it is disposed, after any flush.
/// </summary>
/// <remarks>
/// The streams are never disposed. BouncyCastle exceptions are not translated here: each service maps them to a
/// message about its own operation.
/// </remarks>
internal static class CipherPump
{
    /// <summary>Encrypts <paramref name="input"/> into <paramref name="output"/>, reporting the bytes read.</summary>
    internal static Task EncryptAsync(
        IBufferedCipher cipher, Stream input, Stream output, int bufferSize, IProgress<int>? progress, CancellationToken cancellationToken)
        => RunAsync(cipher, input, output, bufferSize, readProgress: progress, writeProgress: null, cancellationToken);

    /// <summary>Decrypts <paramref name="input"/> into <paramref name="output"/>, reporting the bytes written.</summary>
    internal static Task DecryptAsync(
        IBufferedCipher cipher, Stream input, Stream output, int bufferSize, IProgress<int>? progress, CancellationToken cancellationToken)
        => RunAsync(cipher, input, output, bufferSize, readProgress: null, writeProgress: progress, cancellationToken);

    private static async Task RunAsync(
        IBufferedCipher cipher,
        Stream input,
        Stream output,
        int bufferSize,
        IProgress<int>? readProgress,
        IProgress<int>? writeProgress,
        CancellationToken cancellationToken)
    {
        // One update returns at most what it was given plus what the cipher had held back, which is less than two
        // blocks (GCM decryption keeps a partial block and the tag). Stream ciphers hold nothing and have no block.
        var transformedSize = bufferSize + 2 * cipher.GetBlockSize();

        var source = ArrayPool<byte>.Shared.Rent(bufferSize);
        var transformed = ArrayPool<byte>.Shared.Rent(transformedSize);
        try
        {
            int bytesRead;
            while ((bytesRead = await input.ReadAsync(source, 0, bufferSize, cancellationToken).ConfigureAwait(false)) > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var count = cipher.ProcessBytes(source, 0, bytesRead, transformed, 0);
                await WriteAsync(transformed, count).ConfigureAwait(false);
                readProgress?.Report(bytesRead);
            }

            // The padding for ECB and CBC, the tag for GCM. The allocating overload is deliberate: it is the one that
            // knows when there is nothing to finish.
            var final = cipher.DoFinal();
            try
            {
                await WriteAsync(final, final.Length).ConfigureAwait(false);
            }
            finally
            {
                Array.Clear(final, 0, final.Length);
            }

            await output.FlushAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            // Either buffer holds plaintext, depending on the direction: it must not linger in the shared pool.
            ArrayPool<byte>.Shared.Return(source, clearArray: true);
            ArrayPool<byte>.Shared.Return(transformed, clearArray: true);
        }

        async Task WriteAsync(byte[] data, int count)
        {
            if (count == 0)
                return;

            await output.WriteAsync(data, 0, count, cancellationToken).ConfigureAwait(false);
            writeProgress?.Report(count);
        }
    }
}
