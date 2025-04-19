using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class BerrycraftAbilityCastDescriptor : Descriptor
{
    public BerrycraftAbilityCastDescriptor(string template) : base(template, typeof(BerrycraftAbility))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        return _template;
    }
}