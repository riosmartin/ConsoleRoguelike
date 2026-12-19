using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Items.Instances;
public class ClothRoll : BaseItem
{
    public ClothRoll(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 1.0f, 12) { }
}