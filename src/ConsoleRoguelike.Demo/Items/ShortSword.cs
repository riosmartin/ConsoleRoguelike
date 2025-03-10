using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class ShortSword : Item, MeleeWeapon
{
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }

    public ShortSword()
    {
        Id = Guid.NewGuid();
        Condition = new ResourceI(100, 100, false);
    }

    public Attack GetMeleeAttack()
    {
        return new Attack(4);
    }
}