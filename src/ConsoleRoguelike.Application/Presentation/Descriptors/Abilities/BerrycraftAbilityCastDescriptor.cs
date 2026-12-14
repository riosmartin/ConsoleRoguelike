using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class BerrycraftAbilityCastDescriptor : Descriptor
{
    public BerrycraftAbilityCastDescriptor(string templateKey) : base(templateKey, typeof(BerrycraftAbility))
    {

    }
}
