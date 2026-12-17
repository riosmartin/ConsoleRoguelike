namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// An action that does what the test says and records who performed it.
/// </summary>
public class ScriptedAction : CharacterAction
{
    private readonly Action<Character, World, EventBag> _effect;
    public bool ConsumesTurn { get; }
    public List<Character> Performers { get; } = new List<Character>();
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();

    public ScriptedAction(bool consumesTurn = true, Action<Character, World, EventBag> effect = null)
    {
        ConsumesTurn = consumesTurn;
        _effect = effect;
    }

    /// <summary>
    /// Takes the party of the performer to the map.
    /// </summary>
    public static ScriptedAction Travel(TileMap destination)
    {
        return new ScriptedAction(effect: (performer, world, eventBag) => world.ChangeMap(destination, new Point(4, 4), (PlayerCharacter)performer));
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }

    public ActionResult Validate(Character performer, World world)
    {
        return ValidationResult;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Performers.Add(performer);
        _effect?.Invoke(performer, world, eventBag);
    }
}
