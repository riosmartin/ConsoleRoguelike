using ConsoleRoguelike.Demo.Items.Instances;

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
        return new Apple(_rng.Next(25, 101), _rng.Next(25, 101));
    }

    public ShortSword GenerateShortSword()
    {
        return new ShortSword(_rng.Next(25, 101), _rng.Next(25, 101));
    }

    public LongSword GenerateLongSword()
    {
        return new LongSword(_rng.Next(25, 101), _rng.Next(25, 101));
    }

    public LeatherArmor GenerateLeatherArmor()
    {
        return new LeatherArmor(_rng.Next(25, 101), _rng.Next(25, 101));
    }

    public PlateArmor GeneratePlateArmor()
    {
        return new PlateArmor(_rng.Next(25, 101), _rng.Next(25, 101));
    }
}