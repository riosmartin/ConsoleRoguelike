using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public class ItemGenerator
{
    private readonly Random _rng;

    public ItemGenerator()
    {
        _rng = new Random();
    }

    public Apple GenerateApple()
    {
        return new Apple(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public PurpleBerry GeneratePurpleBerry()
    {
        return new PurpleBerry(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public RedPotion GenerateRedPotion()
    {
        return new RedPotion(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public BluePotion GenerateBluePotion()
    {
        return new BluePotion(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public BlackPotion GenerateBlackPotion()
    {
        return new BlackPotion(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public GreenPotion GenerateGreenPotion()
    {
        return new GreenPotion(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public SparkWand GenerateSparkWand()
    {
        return new SparkWand(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public ShortSword GenerateShortSword()
    {
        return new ShortSword(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)), Material.Wood);
    }

    public LongSword GenerateLongSword()
    {
        return new LongSword(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)), Material.Wood);
    }

    public LeatherArmor GenerateLeatherArmor()
    {
        return new LeatherArmor(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public PlateCuirass GeneratePlateArmor()
    {
        return new PlateCuirass(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }
}