using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public class BaseUsableOnTileItem : BaseItem, UsableOnTileItem
{
    public TileTargetAbility UseAbility { get; }
    public int Range => UseAbility.Range;
    public Dictionary<CharacterResource, int> UseCost => UseAbility.AbilityCosts;
    public int ConditionCost { get; }

    public BaseUsableOnTileItem(Guid id, 
                                ResourceI condition, 
                                int quality,
                                float weight, 
                                int baseValue, 
                                TileTargetAbility useAbility,
                                int conditionCost) : base(id, condition, quality, weight, baseValue)
    {
        UseAbility = useAbility;
        ConditionCost = conditionCost;
    }


    public void Use(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        UseAbility.Cast(user, targetTile, world, eventBag);
    }

    public ActionResult ValidateUse(Humanoid user, Point targetTile, World world)
    {
        return UseAbility.ValidateCasting(user, targetTile, world); 
    }

    public void AfterUsed(Humanoid user, Point targetTile, World world)
    {
        if (ConditionCost > 0)
        {
            AlterCondition(-ConditionCost);
            if (Condition.CurrentValue == 0)
                user.RemoveItem(this);
        }
    }
}