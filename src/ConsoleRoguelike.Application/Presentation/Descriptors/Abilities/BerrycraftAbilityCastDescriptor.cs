using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class BerrycraftAbilityCastDescriptor : Descriptor<Ability>
{
    public BerrycraftAbilityCastDescriptor(string template) : base(template, typeof(BerrycraftAbility))
    {

    }

    protected override string BuildDescription(Character character, Ability element)
    {
        return _template;
    }
}