using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public abstract class BaseEquipment : BaseItem, Equipment
{
    public IList<CharacterMutator> CharacterMutators { get; private set; }
    public BodyPart[] BodyParts { get; }
    public virtual bool IsTwoHanded => false;

    protected BaseEquipment(Guid id, 
                            ItemCategory itemCategory, 
                            ItemCondition condition, 
                            ItemQuality quality, 
                            float weight, 
                            int baseValue,
                            BodyPart[] bodyParts) : base(id, itemCategory, condition, quality, weight, baseValue)
    {
        CharacterMutators = new List<CharacterMutator>();
        BodyParts = bodyParts;
    }

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("characterMutators", CharacterMutators);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        CharacterMutators = reader.Read<List<CharacterMutator>>("characterMutators");
    }

    public void AddCharacterMutator(CharacterMutator mutator)
    {
        //TODO : Identify existing (matching) mutator and add value instead of duplicating.
        CharacterMutators.Add(mutator);
    }

    public void RemoveCharacterMutator(CharacterMutator mutator)
    {
        CharacterMutators.Remove(mutator);
    }

    public void OnEquipped(Character character, EventBag eventBag)
    {
        foreach(CharacterMutator mutator in CharacterMutators)
        {
            mutator.Mutate(character, eventBag);
        }
    }

    public void OnUnequipped(Character character, EventBag eventBag)
    {
        foreach (CharacterMutator mutator in CharacterMutators)
        {
            mutator.Unmutate(character, eventBag);
        }
    }
}