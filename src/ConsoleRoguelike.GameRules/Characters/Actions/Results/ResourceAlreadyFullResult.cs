namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record ResourceAlreadyFullResult : ActionResult
{
    public Character Character { get; }
    public CharacterResource Resource { get; }

    public ResourceAlreadyFullResult(Character character, CharacterResource resource)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Resource = resource;
    }
}