using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Generic;

public class GenericDescriptor : Descriptor<object>
{
    public GenericDescriptor(string template) : base(template, typeof(object))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        return _template;
    }
}