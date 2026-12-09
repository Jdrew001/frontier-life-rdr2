using System.Collections.Generic;
using Xunit;

namespace Frontier.Core.Tests;

public sealed class FeatureFlagSnapshotTests
{
    [Theory]
    [InlineData("example.enabled", true)]
    [InlineData("example.disabled", false)]
    [InlineData("example.missing", false)]
    [InlineData("EXAMPLE.ENABLED", false)]
    public void ReadsExplicitValuesAndDefaultsMissingFlagsToDisabled(string featureId, bool expected)
    {
        var flags = new FeatureFlagSnapshot(new Dictionary<string, bool>
        {
            ["example.enabled"] = true,
            ["example.disabled"] = false
        });

        Assert.Equal(expected, flags.IsEnabled(featureId));
    }

    [Fact]
    public void CopiesFlagValuesAtConstruction()
    {
        var values = new Dictionary<string, bool> { ["example.feature"] = true };
        var flags = new FeatureFlagSnapshot(values);

        values["example.feature"] = false;

        Assert.True(flags.IsEnabled("example.feature"));
    }
}
