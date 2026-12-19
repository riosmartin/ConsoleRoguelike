using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Items.Instances;
public class AloeVera : BaseItem
{
    public AloeVera(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, ItemCategory.Misc, condition, quality, 0.1f, 8) { }
}