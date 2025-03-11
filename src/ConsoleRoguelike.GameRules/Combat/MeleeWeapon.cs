namespace ConsoleRoguelike.GameRules.Combat;

public interface MeleeWeapon
{
    public int MeleeDamage { get; }
    public Attack GetMeleeAttack();
}