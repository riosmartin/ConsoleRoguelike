using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public abstract class BaseEquipment : BaseItem, Equipment
{
    protected virtual bool HasNewIntrinsicModifiers => false;
    internal List<CharacterMutator> LegacyMutators { get; private set; }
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
        writer.Write("equipmentProfileVersion", 1);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        List<CharacterMutator> restored = reader.Read<List<CharacterMutator>>("characterMutators");
        if (!reader.Has("equipmentProfileVersion"))
        {
            LegacyMutators = restored.ToList();
            CharacterMutators = HasNewIntrinsicModifiers ? CharacterMutators.Concat(restored).ToList() : restored;
        }
        else
        {
            LegacyMutators = null;
            CharacterMutators = restored;
        }
    }

    internal void FinishLegacyUpgrade(Character wearer, EventBag events)
    {
        if (LegacyMutators == null)
            return;
        Enchantment?.UpgradeLegacyEffects(this);
        if (wearer != null)
        {
            foreach (CharacterMutator mutator in LegacyMutators)
                mutator.Unmutate(wearer, events);
            OnEquipped(wearer, events);
        }
        LegacyMutators = null;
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