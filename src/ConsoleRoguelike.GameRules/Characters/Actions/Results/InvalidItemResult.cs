using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record InvalidItemResult : ActionResult
{
    public Item Item { get; }

    public InvalidItemResult(Item item)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
    }
}