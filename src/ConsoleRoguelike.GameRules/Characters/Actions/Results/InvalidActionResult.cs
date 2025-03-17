namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record InvalidActionResult : ActionResult
{
    public string Message { get; private set; }

    public InvalidActionResult(string message)
    {
        Message = message;
    }
}