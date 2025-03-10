using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class ShortSword : Item, MeleeWeapon
{
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }
    public float Weight { get; private set; }

    public ShortSword(int condition = 100)
    {
        Id = Guid.NewGuid();
        Condition = new ResourceI(condition, 100, false);
        Weight = 1;
    }

    public Attack GetMeleeAttack()
    {
        return new Attack(4);
    }
}