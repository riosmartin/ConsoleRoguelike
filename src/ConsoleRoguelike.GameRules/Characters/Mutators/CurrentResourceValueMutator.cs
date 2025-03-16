using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Mutators;

public class CurrentResourceValueMutator : CharacterMutator
{
    public CharacterResource Resource { get; private set; }
    public int Value { get; private set; }

    public CurrentResourceValueMutator(CharacterResource resource, int value)
    {
        if (value == 0)
            throw new ArgumentException($"Mutator value must be nonzero");
        Resource = resource;
        Value = value;
    }

    public void Mutate(Character character, EventBag eventBag)
    {
        character.AlterResourceCurrentValue(Resource, Value, eventBag);
    }

    public void Unmutate(Character character, EventBag eventBag)
    {
        character.AlterResourceCurrentValue(Resource, -Value, eventBag);
    }
}