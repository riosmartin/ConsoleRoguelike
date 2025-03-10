using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Humanoid : Character
{
    public Item GetEquipment(BodyPart bodyPart);
    public void EquipItem(Item item, BodyPart bodyPart, EventBag eventBag);
    public void UnequipItem(BodyPart bodyPart, EventBag eventBag);
}