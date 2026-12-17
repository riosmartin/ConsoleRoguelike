using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

/// <summary>
/// Water to carry. Crafting with it gives the empty flask back.
/// </summary>
public class WaterFlask : BaseItem, CraftingSourceProvider
{
    public bool IsSpentByUse => true;
    public Dictionary<CharacterResource, int> CraftingCosts { get; }

    public WaterFlask(Guid id,
                      ItemCondition condition,
                      ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 0.25f, 12)
    {
        CraftingCosts = new Dictionary<CharacterResource, int>();
    }

    public bool Provides(CraftingSource source)
    {
        return source is CraftingSource.Water;
    }

    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
        user.AddItem(new EmptyFlask(Guid.NewGuid(), new ItemCondition(Condition.CurrentValue), new ItemQuality(Quality.CurrentValue)));
    }
}
