using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Generic;

public class GenericDescriptor : Descriptor
{
    public GenericDescriptor(string templateKey) : base(templateKey, typeof(object))
    {

    }
}
