using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class LeatherArmor : Item, Armor
{
    public Guid Id { get; private set; }
    public ResourceI Condition { get; private set; }
    public float Weight { get; private set; }
    public int ArmorValue { get; private set; }
    public LeatherArmor()
    {
        Id = Guid.NewGuid();
        Condition = new ResourceI(100, 100, false);
        ArmorValue = 4;
        Weight = 4;
    }
}