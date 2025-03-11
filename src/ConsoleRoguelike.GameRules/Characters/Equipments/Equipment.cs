using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public interface Equipment
{
    public IList<CharacterMutator> Mutators { get; }
    public BodyPart[] BodyParts { get; }
    public void AddMutator(CharacterMutator mutator);
    public void OnEquipped(Character character, EventBag eventBag);
    public void OnUnequipped(Character character, EventBag eventBag);
}