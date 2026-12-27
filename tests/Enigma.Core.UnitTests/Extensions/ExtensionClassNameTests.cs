using System;
using System.Linq;
using Enigma.Core.UnitTests.Infrastructure;
using Xunit;

namespace Enigma.Core.UnitTests.Extensions;

public class ExtensionClassNameTests
{
    // One class per extended type, named after it.
    [Fact]
    public void ExtensionsNamespace_ExportsOneClassPerReceiverType()
        => Assert.Equal(
            ["ByteArrayExtensions", "StreamExtensions", "StringExtensions"],
            BouncyCastleIsolation.ExportedTypes("Enigma.Core.Extensions")
                .Where(type => !type.IsNested)
                .Select(type => type.Name)
                .Order(StringComparer.Ordinal));
}
