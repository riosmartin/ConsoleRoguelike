namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record NotEnoughItemConditionResult : ActionResult
{
    public int CurrentItemCondition { get; }
    public int ConditionCost { get; }

    public NotEnoughItemConditionResult(int currentItemCondition, int conditionCost)
    {
        CurrentItemCondition = currentItemCondition;
        ConditionCost = conditionCost;
    }
}