using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class LeatherArmor : Item, Armor
{
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }
    public int ArmorValue => 4;

    public LeatherArmor()
    {
        Id = Guid.NewGuid();
        Condition = new ResourceI(100, 100, false);
    }
}