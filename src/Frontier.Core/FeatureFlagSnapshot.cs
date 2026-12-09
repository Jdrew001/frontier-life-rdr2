using System;
using System.Collections.Generic;

namespace Frontier.Core;

/// <summary>Holds a fixed set of feature flags for a session.</summary>
public sealed class FeatureFlagSnapshot : IFeatureFlags
{
    private readonly Dictionary<string, bool> _flags = new(StringComparer.Ordinal);

    public FeatureFlagSnapshot(IReadOnlyDictionary<string, bool> flags)
    {
        if (flags is null)
        {
            throw new ArgumentNullException(nameof(flags));
        }

        foreach (var flag in flags)
        {
            _flags.Add(flag.Key, flag.Value);
        }
    }

    /// <inheritdoc />
    public bool IsEnabled(string featureId)
    {
        return _flags.TryGetValue(featureId, out bool enabled) && enabled;
    }
}
