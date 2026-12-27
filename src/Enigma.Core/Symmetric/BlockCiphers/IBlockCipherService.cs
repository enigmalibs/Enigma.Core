using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Core.Padding;

namespace Enigma.Core.Symmetric.BlockCiphers;

/// <summary>
/// Provides cryptographic services for block cipher operations. Encrypts and decrypts stream data with
/// a caller-supplied key, IV/nonce, mode of operation, and padding scheme, supporting asynchronous
/// operation with progress reporting and cancellation.
/// </summary>
public interface IBlockCipherService
{
    /// <summary>
    /// Encrypts data from the input stream to the output stream.
    /// </summary>
    /// <param name="input">The input stream containing the plaintext data.</param>
    /// <param name="output">The output stream where encrypted data will be written.</param>
    /// <param name="key">The secret key.</param>
    /// <param name="iv">
    /// The initialization vector / nonce. Required for <see cref="BlockCipherMode.Cbc"/>,
    /// <see cref="BlockCipherMode.Ctr"/> and <see cref="BlockCipherMode.Gcm"/>; pass <c>null</c> for
    /// <see cref="BlockCipherMode.Ecb"/>.
    /// </param>
    /// <param name="mode">The block cipher mode of operation.</param>
    /// <param name="padding">
    /// The padding scheme, applied only for block-aligned modes (<see cref="BlockCipherMode.Ecb"/> /
    /// <see cref="BlockCipherMode.Cbc"/>); ignored for stream-like modes (CTR/GCM). Defaults to
    /// <see cref="PaddingScheme.Pkcs7"/>.
    /// </param>
    /// <param name="gcmMacSizeBits">
    /// The authentication tag size in bits, used only when <paramref name="mode"/> is
    /// <see cref="BlockCipherMode.Gcm"/>; must satisfy <see cref="GcmMacSize.IsValid"/>. Defaults to
    /// <see cref="GcmMacSize.MaxBits"/>.
    /// </param>
    /// <param name="associatedData">
    /// Optional additional authenticated data (AAD), used only when <paramref name="mode"/> is
    /// <see cref="BlockCipherMode.Gcm"/>: it is authenticated but not encrypted, and the same value must
    /// be supplied on decryption or authentication fails. Must be <c>null</c> or empty for the other
    /// modes. Defaults to <c>null</c>.
    /// </param>
    /// <param name="progress">Optional progress reporting mechanism that reports bytes processed.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous encryption operation.</returns>
    Task EncryptAsync(
        Stream input,
        Stream output,
        byte[] key,
        byte[]? iv,
        BlockCipherMode mode,
        PaddingScheme padding = PaddingScheme.Pkcs7,
        int gcmMacSizeBits = GcmMacSize.MaxBits,
        byte[]? associatedData = null,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Decrypts data from the input stream to the output stream.
    /// </summary>
    /// <param name="input">The input stream containing the encrypted data.</param>
    /// <param name="output">The output stream where decrypted data will be written.</param>
    /// <param name="key">The secret key.</param>
    /// <param name="iv">
    /// The initialization vector / nonce that was used for encryption. Required for
    /// <see cref="BlockCipherMode.Cbc"/>, <see cref="BlockCipherMode.Ctr"/> and
    /// <see cref="BlockCipherMode.Gcm"/>; pass <c>null</c> for <see cref="BlockCipherMode.Ecb"/>.
    /// </param>
    /// <param name="mode">The block cipher mode of operation.</param>
    /// <param name="padding">
    /// The padding scheme that was used, applied only for block-aligned modes
    /// (<see cref="BlockCipherMode.Ecb"/> / <see cref="BlockCipherMode.Cbc"/>); ignored for stream-like
    /// modes (CTR/GCM). Defaults to <see cref="PaddingScheme.Pkcs7"/>.
    /// </param>
    /// <param name="gcmMacSizeBits">
    /// The authentication tag size in bits, used only when <paramref name="mode"/> is
    /// <see cref="BlockCipherMode.Gcm"/>; must satisfy <see cref="GcmMacSize.IsValid"/>. Defaults to
    /// <see cref="GcmMacSize.MaxBits"/>.
    /// </param>
    /// <param name="associatedData">
    /// Optional additional authenticated data (AAD), used only when <paramref name="mode"/> is
    /// <see cref="BlockCipherMode.Gcm"/>: it must match the value supplied on encryption or
    /// authentication fails (surfacing as a <see cref="CryptographicException"/>).
    /// Must be <c>null</c> or empty for the other modes. Defaults to <c>null</c>.
    /// </param>
    /// <param name="progress">Optional progress reporting mechanism that reports bytes processed.</param>
    /// <param name="cancellationToken">Optional cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous decryption operation.</returns>
    /// <remarks>
    /// <para>
    /// <b>Discard the output if this method throws.</b> Data is written as it is decrypted, and a
    /// <see cref="BlockCipherMode.Gcm"/> tag can only be checked once the whole input has been read. When the
    /// input was tampered with, everything but its end has therefore already reached <paramref name="output"/>,
    /// unauthenticated, by the time the exception is raised. Do not act on the output before the returned task
    /// has completed successfully.
    /// </para>
    /// <para>
    /// The other modes authenticate nothing: tampered input may decrypt to wrong data without any exception.
    /// </para>
    /// </remarks>
    /// <exception cref="CryptographicException">
    /// The data could not be authenticated (<see cref="BlockCipherMode.Gcm"/>), or its length or padding is
    /// invalid. <paramref name="output"/> may already hold data, which must be discarded.
    /// </exception>
    Task DecryptAsync(
        Stream input,
        Stream output,
        byte[] key,
        byte[]? iv,
        BlockCipherMode mode,
        PaddingScheme padding = PaddingScheme.Pkcs7,
        int gcmMacSizeBits = GcmMacSize.MaxBits,
        byte[]? associatedData = null,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default);
}
