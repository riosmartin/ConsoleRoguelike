using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record ItemNotFoundResult : ActionResult
{
    public Item Item { get; private set; }

    public ItemNotFoundResult(Item item)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
    }
}