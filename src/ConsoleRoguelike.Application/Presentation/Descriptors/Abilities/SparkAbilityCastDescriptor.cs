using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class SparkAbilityCastDescriptor : Descriptor<Ability>
{
    private static readonly string ScaledDamageTemplate = "{ScaledDamage}";
    public SparkAbilityCastDescriptor(string template) : base(template, typeof(SparkAbility))
    {

    }

    protected override string BuildDescription(Character character, Ability element)
    {
        SparkAbility sparkAbility = (SparkAbility)element;
        return _template.Replace(ScaledDamageTemplate, $"{sparkAbility.GetScaledDamage(character)}", StringComparison.CurrentCultureIgnoreCase);
    }
}