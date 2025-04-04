using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class SparkAbilityCastDescriptor : Descriptor<Ability>
{
    public override string GetDescription(Character character, Ability element)
    {
        if (element is not SparkAbility sparkAbility)
            throw new InvalidDescriptorElementException<SparkAbilityCastDescriptor>(typeof(SparkAbility));

        return $"Deals {sparkAbility.GetScaledDamage(character)} Arcane damage";
    }
}