using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors;

public abstract class Descriptor<T>
{
    public abstract string GetDescription(Character character, T element);
}