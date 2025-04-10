using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Armor : Equipment
{
    public int ArmorValue { get; }
    public void AlterArmorValue(int delta, EventBag eventBag);
}