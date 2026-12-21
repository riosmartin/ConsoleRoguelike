using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Mutators;

public class StatMutator : CharacterMutator
{
    public CharacterStat Stat { get; private set; }
    public float Value { get; private set; }

    public StatMutator(CharacterStat stat, float value)
    {
        if (value == 0)
            throw new ArgumentException($"Mutator value must be nonzero");
        Stat = stat;
        Value = value;
    }

    public void Mutate(Character character, EventBag eventBag)
    {
        character.AlterStat(Stat, Value, eventBag);
    }

    public void Unmutate(Character character, EventBag eventBag)
    {
        character.AlterStat(Stat, -Value, eventBag);
    }
}