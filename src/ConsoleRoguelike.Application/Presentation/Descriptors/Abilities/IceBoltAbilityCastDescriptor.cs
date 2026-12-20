using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class IceBoltAbilityCastDescriptor : Descriptor
{
    public IceBoltAbilityCastDescriptor(string templateKey) : base(templateKey, typeof(IceBoltAbility)) { }

    protected override (string Name, object Value)[] GetArguments(Character character, object element) =>
        new (string, object)[] { ("scaledDamage", ((IceBoltAbility)element).GetScaledDamage(character)) };
}
