using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A mutator kind the presentation layer doesn't know about.
/// </summary>
public class UnknownTestCharacterMutator : CharacterMutator
{
    public void Mutate(Character character, EventBag eventBag)
    {

    }

    public void Unmutate(Character character, EventBag eventBag)
    {

    }
}
