using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseMagicWand : BaseUsableOnTileItem
{
    public readonly TileTargetAbility Ability;
    public const int ConditionCost = 25;
    public BaseMagicWand(Guid id,
                         ItemCondition condition, 
                         ItemQuality quality, 
                         int baseValue, 
                         TileTargetAbility ability) : base(id, ItemCategory.Wand, condition, quality, 0.2f, baseValue, ability.AbilityCosts.Single(x => x.Key == CharacterResource.Sp).Value, ability.Range, ability.Cooldown, 0)
    {
        Ability = ability;
    }

    public override void Use(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        Ability.Cast(user, targetTile, world, eventBag);
    }

    public override ActionResult ValidateUse(Humanoid user, Point targetTile, World world)
    {
        return Ability.ValidateCasting(user, targetTile, world);
    }

    public override void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        AlterCondition(-10, eventBag);
        if (Condition.CurrentValue == 0)
        {
            user.RemoveItem(this);
            user.AddItem(new InertWand(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(Quality.CurrentValue)));
        }
            
    }
}