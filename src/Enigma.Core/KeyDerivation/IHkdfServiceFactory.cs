namespace Enigma.Core.KeyDerivation;

/// <summary>
/// Factory for creating <see cref="IHkdfService"/> instances. The hash, salt, label and output length are
/// supplied per call on the returned service.
/// </summary>
public interface IHkdfServiceFactory
{
    /// <summary>Creates an HKDF key-derivation service.</summary>
    /// <returns>A configured HKDF service.</returns>
    IHkdfService CreateHkdfService();
}
