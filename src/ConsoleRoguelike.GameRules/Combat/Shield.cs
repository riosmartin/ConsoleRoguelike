namespace ConsoleRoguelike.GameRules.Combat;

public interface Shield : Armor
{
    float BlockChance { get; }
    float Absorption { get; }
    float RangedBlockBonus { get; }
}
