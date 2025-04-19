using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class SparkAbilityCastDescriptor : Descriptor
{
    private static readonly string ScaledDamageTemplate = "{ScaledDamage}";
    public SparkAbilityCastDescriptor(string template) : base(template, typeof(SparkAbility))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        SparkAbility sparkAbility = (SparkAbility)element;
        return _template.Replace(ScaledDamageTemplate, $"{sparkAbility.GetScaledDamage(character)}", StringComparison.CurrentCultureIgnoreCase);
    }
}