namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record InvalidPerformerResult : ActionResult
{
    public Character Performer { get; }

    public InvalidPerformerResult(Character performer)
    {
        Performer = performer ?? throw new ArgumentNullException(nameof(performer));
    }
}