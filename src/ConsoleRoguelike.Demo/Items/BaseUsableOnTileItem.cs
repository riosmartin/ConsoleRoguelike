using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseUsableOnTileItem : BaseItem, UsableOnTileItem
{
    public int Range { get; }
    public Dictionary<CharacterResource, int> UseCost { get; }
    public int Cooldown { get; }
    public int RemainingCooldown { get; private set; }

    public BaseUsableOnTileItem(Guid id,
                                ItemCategory category,
                                ItemCondition condition,
                                ItemQuality quality,
                                float weight,
                                int baseValue,
                                int spCost,
                                int range,
                                int cooldown,
                                int remainingCooldown) : base(id, category, condition, quality, weight, baseValue)
    {
        UseCost = new Dictionary<CharacterResource, int> { { CharacterResource.Sp, spCost } };
        Cooldown = cooldown;
        RemainingCooldown = remainingCooldown;
        Range = range;
    }


    public abstract void Use(Humanoid user, Point targetTile, World world, EventBag eventBag);

    public abstract ActionResult ValidateUse(Humanoid user, Point targetTile, World world);

    public abstract void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag);

    public void ReduceCooldown(EventBag eventBag)
    {
        if (RemainingCooldown > 0)
            RemainingCooldown--;
    }

    public void IncurCooldown(EventBag eventBag)
    {
        RemainingCooldown = Cooldown;
    }

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("remainingCooldown", RemainingCooldown);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        RemainingCooldown = reader.Read<int>("remainingCooldown");
    }
}
