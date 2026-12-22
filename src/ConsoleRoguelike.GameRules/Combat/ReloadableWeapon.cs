namespace ConsoleRoguelike.GameRules.Combat;

public interface ReloadableWeapon : RangedWeapon
{
    bool IsLoaded { get; }
    void Reload();
    void Unload();
}
