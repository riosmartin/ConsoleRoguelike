using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public abstract class BaseEquipment : BaseItem, Equipment
{
    public IList<CharacterMutator> Mutators { get; private set; }
    public BodyPart[] BodyParts { get; }

    protected BaseEquipment(Guid id, 
                            ItemCategory itemCategory, 
                            ItemCondition condition, 
                            ItemQuality quality, 
                            float weight, 
                            int baseValue,
                            BodyPart[] bodyParts) : base(id, itemCategory, condition, quality, weight, baseValue)
    {
        Mutators = new List<CharacterMutator>();
        BodyParts = bodyParts;
    }

    public void AddCharacterMutator(CharacterMutator mutator)
    {
        //TODO : Identify existing (matching) mutator and add value instead of duplicating.
        Mutators.Add(mutator);
    }

    public void RemoveCharacterMutator(CharacterMutator mutator)
    {
        Mutators.Remove(mutator);
    }

    public void OnEquipped(Character character, EventBag eventBag)
    {
        foreach(CharacterMutator mutator in Mutators)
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