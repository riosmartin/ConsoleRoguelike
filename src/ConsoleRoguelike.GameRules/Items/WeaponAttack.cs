using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Items;

public class WeaponAttack
{
    public int Damage { get; private set; }
    public DamageType DamageType { get; private set; }

}