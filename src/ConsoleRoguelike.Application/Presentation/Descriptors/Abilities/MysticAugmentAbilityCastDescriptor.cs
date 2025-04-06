using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class MysticAugmentAbilityCastDescriptor : Descriptor<Ability>
{
    public override string GetDescription(Character character, Ability element)
    {
        if (element is not MysticAugmentAbility mysticAugmentAbility)
            throw new InvalidDescriptorElementException<MysticAugmentAbilityCastDescriptor>(typeof(MysticAugmentAbility));

        return $"Improve a potion or wand's quality by {mysticAugmentAbility.GetAdjustedQualityImprovement(character)}";
    }
}