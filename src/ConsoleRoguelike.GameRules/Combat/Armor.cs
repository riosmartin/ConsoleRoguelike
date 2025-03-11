using ConsoleRoguelike.GameRules.Characters.Equipments;

namespace ConsoleRoguelike.GameRules.Combat;

public interface Armor : Equipment
{
    public int ArmorValue { get; }
}