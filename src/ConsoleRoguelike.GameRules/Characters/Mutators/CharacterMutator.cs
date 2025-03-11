using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Mutators;

public interface CharacterMutator
{
    public void Mutate(Character character, EventBag eventBag);
    public void Unmutate(Character character, EventBag eventBag);
}