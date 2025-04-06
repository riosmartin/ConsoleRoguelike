using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;

public class BerrycraftAbilityCastDescriptor : Descriptor<Ability>
{
    public BerrycraftAbilityCastDescriptor(string template) : base(template)
    {

    }

    public override string GetDescription(Character character, Ability element)
    {
        if (element is not BerrycraftAbility berrycraftAbility)
            throw new InvalidDescriptorElementException<BerrycraftAbilityCastDescriptor>(typeof(BerrycraftAbility));

        return _template;
    }
}