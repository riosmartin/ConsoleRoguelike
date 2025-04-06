using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors;

public abstract class Descriptor<T>
{
    protected readonly string _template;

    protected Descriptor(string template)
    {
        _template = template ?? throw new ArgumentNullException(nameof(template));
    }

    public abstract string GetDescription(Character character, T element);
}