using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseEquipment : Equipment
{

    public IList<CharacterMutator> Mutators { get; private set; }
    public BodyPart[] BodyParts { get; private set; }

    public BaseEquipment(BodyPart[] bodyParts)
    {
        BodyParts = bodyParts;
        Mutators = new List<CharacterMutator>();
    }

    public void AddMutator(CharacterMutator mutator)
    {
        //TODO : Identify existing (matching) mutator and add value instead of duplicating.
        Mutators.Add(mutator);
    }

    public void OnEquipped(Character character, EventBag eventBag)
    {
        foreach (CharacterMutator mutator in Mutators)
        {
            mutator.Mutate(character, eventBag);
        }
    }

    public void OnUnequipped(Character character, EventBag eventBag)
    {
        foreach (CharacterMutator mutator in Mutators)
        {
            mutator.Unmutate(character, eventBag);
        }
    }
}