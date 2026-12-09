namespace Frontier.Core;

/// <summary>Evaluates feature switches using stable, case-sensitive identifiers.</summary>
public interface IFeatureFlags
{
    /// <summary>Returns true if the feature is explicitly enabled. Missing flags are disabled.</summary>
    bool IsEnabled(string featureId);
}
