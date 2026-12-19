using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public interface PassiveAbility : CharacterAbility
{
    public IReadOnlyList<CharacterMutator> Mutations { get; }
}