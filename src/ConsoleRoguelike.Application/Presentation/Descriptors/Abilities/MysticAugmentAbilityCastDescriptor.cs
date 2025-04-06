using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class MysticAugmentAbilityCastDescriptor : Descriptor<Ability>
{
    private static readonly string QualityImprovementToken = "{qualityImprovement}";
    public MysticAugmentAbilityCastDescriptor(string template) : base(template, typeof(MysticAugmentAbility))
    {

    }

    protected override string BuildDescription(Character character, Ability element)
    {
        MysticAugmentAbility mysticAugmentAbility = (MysticAugmentAbility)element;
        return _template.Replace(QualityImprovementToken, $"{mysticAugmentAbility.GetAdjustedQualityImprovement(character)}", StringComparison.CurrentCultureIgnoreCase);
    }
}