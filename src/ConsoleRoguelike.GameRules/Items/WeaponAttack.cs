using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Items;

public class WeaponAttack
{
    public int SpCost { get; private set; }
    public int Damage { get; private set; }
    public DamageType DamageType { get; private set; }

}