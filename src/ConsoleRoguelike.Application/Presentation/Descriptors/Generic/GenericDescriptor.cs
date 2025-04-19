using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Generic;

public class GenericDescriptor : Descriptor
{
    public GenericDescriptor(string template) : base(template, typeof(object))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        return _template;
    }
}