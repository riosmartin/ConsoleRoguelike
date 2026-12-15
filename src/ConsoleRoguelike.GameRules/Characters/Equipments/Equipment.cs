using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public interface Equipment
{
    public IList<CharacterMutator> CharacterMutators { get; }
    public BodyPart[] BodyParts { get; }
    /// <summary>
    /// It is equipped in the main hand and leaves the off hand unusable.
    /// </summary>
    public bool IsTwoHanded { get; }
    public void AddCharacterMutator(CharacterMutator mutator);
    public void RemoveCharacterMutator(CharacterMutator mutator);
    public void OnEquipped(Character character, EventBag eventBag);
    public void OnUnequipped(Character character, EventBag eventBag);
}