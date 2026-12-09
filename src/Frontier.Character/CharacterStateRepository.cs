using Frontier.Core;

namespace Frontier.Character
{
    public sealed class CharacterStateRepository(IModuleStateStore store)
    {
        private const string StateKey = "character";

        public CharacterState LoadOrCreate() =>
            store.Load<CharacterState>(StateKey) ?? CharacterState.CreateDefault();

        public void Save(CharacterState state) => store.Save(StateKey, state);
    }
}
