using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public abstract class AbilityDescriptor<T> where T : Ability
{
    public abstract string GetDescription(Character caster, T ability);
}