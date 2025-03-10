using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Equipments;

public interface Equippable
{
    public BodyPart[] BodyParts { get; }
    public void OnEquipped(Character character, EventBag eventBag);
    public void OnUnequipped(Character character, EventBag eventBag);
}