using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class RottingFeastAbilityCastDescriptor : Descriptor<Ability>
{
    private static readonly string MinHealingToken = "{MinHealing}";
    private static readonly string MaxHealingToken = "{MaxHealing}";

    public RottingFeastAbilityCastDescriptor(string template) : base(template, typeof(RottingFeastAbility))
    {
    }

    protected override string BuildDescription(Character character, Ability element)
    {
        if (element is not RottingFeastAbility rottingFeastAbility)
            throw new InvalidDescriptorElementException<RottingFeastAbilityCastDescriptor>(typeof(RottingFeastAbility));

        return _template.Replace(MinHealingToken, $"{rottingFeastAbility.GetMinHealing(character)}", StringComparison.CurrentCultureIgnoreCase)
                        .Replace(MaxHealingToken, $"{rottingFeastAbility.GetMaxHealing(character)}", StringComparison.CurrentCultureIgnoreCase);
    }
}