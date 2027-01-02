namespace Enigma.Core.KeyDerivation;

/// <summary>
/// Default <see cref="IHkdfServiceFactory"/> implementation. Hands back a stateless
/// <see cref="HkdfService"/>; the hash, salt, label and output length are supplied per call on the returned
/// service.
/// </summary>
public sealed class HkdfServiceFactory : IHkdfServiceFactory
{
    /// <inheritdoc />
    public IHkdfService CreateHkdfService()
        => new HkdfService();
}
