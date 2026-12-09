namespace Frontier.Character
{
    public sealed class CharacterState
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion { get; set; }
        public int ProgressionPoints { get; set; }

        public static CharacterState CreateDefault() =>
            new CharacterState
            {
                SchemaVersion = CurrentSchemaVersion,
                ProgressionPoints = 0
            };
    }
}
