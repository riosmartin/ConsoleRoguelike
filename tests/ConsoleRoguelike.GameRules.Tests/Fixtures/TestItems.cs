namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public static class TestItems
{
    public static BaseItem Create(int baseValue = 100,
                                  int condition = 0,
                                  int quality = 0,
                                  float weight = 1f,
                                  ItemCategory category = ItemCategory.Misc,
                                  ItemRarity rarity = ItemRarity.Common)
    {
        return new BaseItem(Guid.NewGuid(), category, new ItemCondition(condition), new ItemQuality(quality), weight, baseValue, 1f, rarity);
    }
}
