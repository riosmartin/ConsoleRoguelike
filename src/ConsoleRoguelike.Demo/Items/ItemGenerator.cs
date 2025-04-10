using ConsoleRoguelike.Demo.Items.Instances;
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
        return new Apple(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public RedPotion GenerateRedPotion()
    {
        return new RedPotion(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public BluePotion GenerateBluePotion()
    {
        return new BluePotion(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public BlackPotion GenerateBlackPotion()
    {
        return new BlackPotion(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public GreenPotion GenerateGreenPotion()
    {
        return new GreenPotion(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public SparkWand GenerateSparkWand()
    {
        return new SparkWand(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public ShortSword GenerateShortSword()
    {
        return new ShortSword(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public LongSword GenerateLongSword()
    {
        return new LongSword(Guid.NewGuid(), new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public LeatherArmor GenerateLeatherArmor()
    {
        return new LeatherArmor(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }

    public PlateArmor GeneratePlateArmor()
    {
        return new PlateArmor(new ItemCondition(_rng.Next(25, 101)), new ItemQuality(_rng.Next(25, 101)));
    }
}