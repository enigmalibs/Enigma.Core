using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Xunit;

namespace Enigma.Core.UnitTests.Infrastructure;

/// <summary>
/// The reflection walk behind every BouncyCastle isolation test. It looks at what external callers and inheritors can
/// see of a type — base type, interfaces, and the public and protected methods, constructors and fields — and reports
/// each <c>Org.BouncyCastle.*</c> type found there, also inside arrays, by-ref parameters and generic arguments.
/// Properties and events are covered through their accessor methods.
/// </summary>
internal static class BouncyCastleIsolation
{
    private const string ForbiddenNamespaceRoot = "Org.BouncyCastle";

    private const BindingFlags DeclaredMembers = BindingFlags.Public | BindingFlags.NonPublic |
                                                 BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    /// <summary>The exported types of the library: those of the given namespaces, or all of them when none is given.</summary>
    internal static List<Type> ExportedTypes(params string[] namespaces)
        => typeof(CryptoDefaults).Assembly.GetExportedTypes()
            .Where(type => namespaces.Length == 0 || namespaces.Contains(type.Namespace))
            .ToList();

    internal static void AssertNoLeak(IReadOnlyCollection<Type> types)
    {
        // A misspelled namespace would select nothing, and nothing leaks nothing.
        Assert.NotEmpty(types);

        var leaks = FindLeaks(types);
        Assert.True(leaks.Count == 0,
            "BouncyCastle types leaked onto the public surface:" + Environment.NewLine +
            string.Join(Environment.NewLine, leaks));
    }

    internal static List<string> FindLeaks(IEnumerable<Type> types)
    {
        var leaks = new List<string>();
        foreach (var type in types)
        {
            foreach (var referenced in ReferencedTypes(type.BaseType)
                         .Concat(type.GetInterfaces().SelectMany(ReferencedTypes)))
                Check(leaks, referenced, $"{type.FullName} (base/interface)");

            foreach (var method in type.GetMethods(DeclaredMembers).Where(IsExposed))
            {
                foreach (var referenced in ReferencedTypes(method.ReturnType))
                    Check(leaks, referenced, $"{type.FullName}.{method.Name} (return)");
                foreach (var referenced in method.GetParameters().SelectMany(p => ReferencedTypes(p.ParameterType)))
                    Check(leaks, referenced, $"{type.FullName}.{method.Name} (parameter)");
            }

            foreach (var constructor in type.GetConstructors(DeclaredMembers).Where(IsExposed))
                foreach (var referenced in constructor.GetParameters().SelectMany(p => ReferencedTypes(p.ParameterType)))
                    Check(leaks, referenced, $"{type.FullName}.ctor (parameter)");

            foreach (var field in type.GetFields(DeclaredMembers).Where(IsExposed))
                foreach (var referenced in ReferencedTypes(field.FieldType))
                    Check(leaks, referenced, $"{type.FullName}.{field.Name} (field)");
        }

        return leaks;
    }

    // Public or protected (family / family-or-assembly) — the surface visible to external callers
    // and inheritors. Private and internal-only members are not part of the exported contract.
    private static bool IsExposed(MethodBase m) => m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly;
    private static bool IsExposed(FieldInfo f) => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly;

    // Unwrap arrays / by-ref / pointers to their element type, and recurse into generic arguments.
    private static IEnumerable<Type> ReferencedTypes(Type? type)
    {
        if (type is null) yield break;
        if (type.HasElementType)
        {
            foreach (var t in ReferencedTypes(type.GetElementType()))
                yield return t;
            yield break;
        }
        yield return type;
        if (type.IsGenericType)
            foreach (var arg in type.GetGenericArguments())
                foreach (var t in ReferencedTypes(arg))
                    yield return t;
    }

    private static void Check(List<string> leaks, Type type, string where)
    {
        if (type.Namespace is { } ns &&
            (ns == ForbiddenNamespaceRoot || ns.StartsWith(ForbiddenNamespaceRoot + ".", StringComparison.Ordinal)))
            leaks.Add($"{where}: {type.FullName}");
    }
}
