using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record NotEnoughConditionResult : ActionResult
{
    public Item Item { get; }
    public int ConditionCost { get; }

    public NotEnoughConditionResult(Item item, int conditionCost)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        ConditionCost = conditionCost;
    }
}