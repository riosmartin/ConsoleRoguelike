using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Presentation.Identities.Descriptors;

public abstract class Descriptor<T>
{
    protected IParser _parser;
    public Descriptor()
    {
        _parser = new Default();
    }

    public abstract ColoredString GetDescription(T element);
}