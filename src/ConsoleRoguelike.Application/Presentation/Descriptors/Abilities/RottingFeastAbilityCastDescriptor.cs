using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class RottingFeastAbilityCastDescriptor : Descriptor
{
    private static readonly string MinHealingToken = "{MinHealing}";
    private static readonly string MaxHealingToken = "{MaxHealing}";

    public RottingFeastAbilityCastDescriptor(string template) : base(template, typeof(RottingFeastAbility))
    {
    }

    protected override string BuildDescription(Character character, object element)
    {
        RottingFeastAbility rottingFeastAbility = (RottingFeastAbility)element;

        return _template.Replace(MinHealingToken, $"{rottingFeastAbility.GetMinHealing(character)}", StringComparison.CurrentCultureIgnoreCase)
                        .Replace(MaxHealingToken, $"{rottingFeastAbility.GetMaxHealing(character)}", StringComparison.CurrentCultureIgnoreCase);
    }
}