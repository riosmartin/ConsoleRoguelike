namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record InvalidMovementResult : ActionResult
{
    public Point Destination { get; private set; }

    public InvalidMovementResult(Point destination)
    {
        Destination = destination;
    }
}