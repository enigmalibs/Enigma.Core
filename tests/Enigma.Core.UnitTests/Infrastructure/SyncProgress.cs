using System;

namespace Enigma.Core.UnitTests.Infrastructure;

/// <summary>
/// Synchronous <see cref="IProgress{T}"/> implementation that reports values inline on the calling
/// thread, so progress-reporting assertions in tests are deterministic. <see cref="Progress{T}"/> posts
/// them to the thread pool instead.
/// </summary>
internal sealed class SyncProgress<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
