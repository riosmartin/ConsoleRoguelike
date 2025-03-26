using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Worlds;

public class WorldProperties
{
    public CharacterAbilities CharacterAbilities { get; private set; }

    public WorldProperties(CharacterAbilities characterAbilities)
    {
        CharacterAbilities = characterAbilities ?? throw new ArgumentNullException(nameof(characterAbilities));
    }
}