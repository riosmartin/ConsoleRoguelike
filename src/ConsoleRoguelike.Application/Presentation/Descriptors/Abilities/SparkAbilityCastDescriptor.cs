using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class SparkAbilityCastDescriptor : Descriptor
{
    public SparkAbilityCastDescriptor(string templateKey) : base(templateKey, typeof(SparkAbility))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        SparkAbility sparkAbility = (SparkAbility)element;
        return new (string, object)[] { ("scaledDamage", sparkAbility.GetScaledDamage(character)) };
    }
}
