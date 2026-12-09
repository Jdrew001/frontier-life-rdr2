namespace Frontier.Core;

/// <summary>Defines the lifecycle of a module managed by the game host.</summary>
public interface IGameplayModule
{
    /// <summary>Gets a stable, case-sensitive identifier unique to the module.</summary>
    string Id { get; }

    /// <summary>Starts the module for the current Story Mode session.</summary>
    void Start();

    /// <summary>Stops the module and releases its subscriptions and session resources.</summary>
    void Stop();
}
