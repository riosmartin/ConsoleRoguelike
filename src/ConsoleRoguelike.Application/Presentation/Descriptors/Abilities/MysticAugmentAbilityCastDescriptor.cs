using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class MysticAugmentAbilityCastDescriptor : Descriptor
{
    public MysticAugmentAbilityCastDescriptor(string templateKey) : base(templateKey, typeof(MysticAugmentAbility))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        MysticAugmentAbility mysticAugmentAbility = (MysticAugmentAbility)element;
        return new (string, object)[] { ("qualityImprovement", mysticAugmentAbility.GetAdjustedQualityImprovement(character)) };
    }
}
