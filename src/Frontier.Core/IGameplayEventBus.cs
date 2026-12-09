using System;

namespace Frontier.Core;

/// <summary>Delivers typed, in-process gameplay events.</summary>
public interface IGameplayEventBus
{
    /// <summary>Publishes an event synchronously on the calling thread.</summary>
    void Publish<TEvent>(TEvent gameplayEvent) where TEvent : IGameplayEvent;

    /// <summary>Registers a handler and returns a token that removes it when disposed.</summary>
    IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IGameplayEvent;
}
