using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Mutators;

public class AttributeMutator : CharacterMutator
{
    public CharacterAttribute Attribute { get; private set; }
    public int Value { get; private set; }

    public AttributeMutator(CharacterAttribute attribute, int value)
    {
        if (value == 0)
            throw new ArgumentException($"Mutator value must be nonzero");
        Attribute = attribute;
        Value = value;
    }

    public void Mutate(Character character, EventBag eventBag)
    {
        character.AlterAttribute(Attribute, Value, eventBag);
    }

    public void Unmutate(Character character, EventBag eventBag)
    {
        character.AlterAttribute(Attribute, -Value, eventBag);
    }
}