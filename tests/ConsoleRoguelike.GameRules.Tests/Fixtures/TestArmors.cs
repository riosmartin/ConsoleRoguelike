namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestArmor : BaseEquipment, Armor
{
    private readonly Dictionary<Resistance, int> _resistances;

    public TestArmor(BodyPart bodyPart, int physical = 0, int magical = 0, int phantasmal = 0, ItemCategory category = ItemCategory.ArmorLight) : base(Guid.NewGuid(), category, new ItemCondition(50), new ItemQuality(50), 1f, 10, new[] { bodyPart })
    {
        _resistances = new Dictionary<Resistance, int>
        {
            { Resistance.Physical, physical },
            { Resistance.Magical, magical },
            { Resistance.Phantasmal, phantasmal },
        };
    }

    public int GetResistance(Resistance resistance)
    {
        return _resistances[resistance];
    }
}
