namespace ConsoleRoguelike.Application.Tests.Fixtures;

public class TestItemEnchantment : ItemEnchantment
{
    public float ValueModifier => 1f;
    public ItemRarity Rarity => ItemRarity.Rare;

    public void Apply(Item item)
    {

    }

    public bool CanBeAppliedTo(Item item)
    {
        return true;
    }
}
