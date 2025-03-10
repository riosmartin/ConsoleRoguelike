namespace ConsoleRoguelike.GameRules.Combat;

public interface RangedWeapon
{
    public Type AmmoType { get; }
    public Attack GetRangedAttack();
}