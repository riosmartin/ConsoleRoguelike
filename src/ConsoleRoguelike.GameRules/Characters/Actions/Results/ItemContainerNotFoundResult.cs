namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record ItemContainerNotFoundResult : ActionResult
{
    public Point Position { get; private set; }

    public ItemContainerNotFoundResult(Point position)
    {
        Position = position;
    }
}