namespace Frontier.Core;

/// <summary>Reads and writes mod-owned state scoped to one module and save context.</summary>
public interface IModuleStateStore
{
    /// <summary>Loads a state value by key. A null result indicates an absent key.</summary>
    TState? Load<TState>(string key) where TState : class;

    /// <summary>Replaces the stored state for a key.</summary>
    void Save<TState>(string key, TState state) where TState : class;
}
