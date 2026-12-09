using System;
using System.Collections.Generic;
using System.Text.Json;
using Frontier.Core;
using Xunit;

namespace Frontier.Character.Tests;

public sealed class CharacterStateRepositoryTests
{
    [Fact]
    public void LoadOrCreateReturnsDefaultsWhenSaveHasNoCharacterSnapshot()
    {
        var repository = new CharacterStateRepository(new EmptyStateStore());

        var state = repository.LoadOrCreate();

        Assert.Equal(1, state.SchemaVersion);
        Assert.Equal(0, state.ProgressionPoints);
    }

    [Fact]
    public void SaveAndLoadRestoresCharacterSnapshot()
    {
        var store = new InMemoryStateStore();
        var snapshot = CharacterState.CreateDefault();
        snapshot.ProgressionPoints = 12;

        var writer = new CharacterStateRepository(store);
        writer.Save(snapshot);
        var reader = new CharacterStateRepository(store);
        var restored = reader.LoadOrCreate();

        Assert.Equal(snapshot.SchemaVersion, restored.SchemaVersion);
        Assert.Equal(12, restored.ProgressionPoints);
        Assert.NotSame(snapshot, restored);
    }

    [Fact]
    public void LoadOrCreateRestoresEachSavesOwnCharacterSnapshot()
    {
        var firstSave = new InMemoryStateStore();
        var secondSave = new InMemoryStateStore();
        var firstSnapshot = CharacterState.CreateDefault();
        firstSnapshot.ProgressionPoints = 12;
        var secondSnapshot = CharacterState.CreateDefault();
        secondSnapshot.ProgressionPoints = 27;

        new CharacterStateRepository(firstSave).Save(firstSnapshot);
        new CharacterStateRepository(secondSave).Save(secondSnapshot);

        var firstRestored = new CharacterStateRepository(firstSave).LoadOrCreate();
        var secondRestored = new CharacterStateRepository(secondSave).LoadOrCreate();

        Assert.Equal(12, firstRestored.ProgressionPoints);
        Assert.Equal(27, secondRestored.ProgressionPoints);
    }

    private sealed class EmptyStateStore : IModuleStateStore
    {
        public TState? Load<TState>(string key) where TState : class => null;

        public void Save<TState>(string key, TState state) where TState : class =>
            throw new InvalidOperationException("Loading defaults should not write to the store.");
    }

    private sealed class InMemoryStateStore : IModuleStateStore
    {
        private readonly Dictionary<string, string> snapshots = new();

        public TState? Load<TState>(string key) where TState : class =>
            snapshots.TryGetValue(key, out var json) ? JsonSerializer.Deserialize<TState>(json) : null;

        public void Save<TState>(string key, TState state) where TState : class =>
            snapshots[key] = JsonSerializer.Serialize(state);
    }
}
