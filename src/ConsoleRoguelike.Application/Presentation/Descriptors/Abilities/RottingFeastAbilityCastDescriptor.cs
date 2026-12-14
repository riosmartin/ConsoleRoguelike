using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class RottingFeastAbilityCastDescriptor : Descriptor
{
    public RottingFeastAbilityCastDescriptor(string templateKey) : base(templateKey, typeof(RottingFeastAbility))
    {
    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        RottingFeastAbility rottingFeastAbility = (RottingFeastAbility)element;

        return new (string, object)[] { ("minHealing", rottingFeastAbility.GetMinHealing(character)), ("maxHealing", rottingFeastAbility.GetMaxHealing(character)) };
    }
}
