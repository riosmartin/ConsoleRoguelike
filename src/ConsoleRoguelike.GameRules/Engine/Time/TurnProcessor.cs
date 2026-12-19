using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared.Logging;
using System.Reflection;

namespace ConsoleRoguelike.GameRules.Engine.Time;

/// <summary>
/// The steps of a turn, which every <see cref="TimeSystem"/> plays the same way: starting it, performing its actions once
/// validated, and ending it. When each step happens is up to the time system.
/// </summary>
public class TurnProcessor
{
    public delegate void OnInvalidActionResultNotification(Character performer, CharacterAction action, ActionResult actionResult);
    public event OnInvalidActionResultNotification OnInvalidActionResult;

    private readonly Logger _logger;

    public TurnProcessor(Logger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Starts the character's turn, unless it already started.
    /// </summary>
    /// <returns>Whether it started now.</returns>
    public bool StartTurn(Character character, World world, EventBag eventBag)
    {
        if (character.TurnState is not TurnState.WaitingForTurn)
            return false;

        character.StartTurn(world, eventBag);
        if (character is PlayerCharacter)
            world.UpdatePlayerDiscoveries(eventBag);
        return true;
    }

    /// <summary>
    /// Performs the action of the current character if it can afford it and it is valid. If not, it is reported, and an NPC also
    /// loses its turn.
    /// </summary>
    public void ExecuteAction(Character performer, CharacterAction action, World world, EventBag eventBag)
    {
        if (!performer.HasEnoughResources(action.GetActionCosts(performer)))
        {
            HandleInvalidAction(performer, action, new NotEnoughResourcesResult(), world, eventBag);
            return;
        }

        ActionResult actionValidationResult = action.Validate(performer, world);
        if (actionValidationResult is not SuccessfulActionResult)
        {
            if (action is WalkAction walk && world.CurrentMap.GetInhabitantAt(world.CurrentMap.GetInhabitantPosition(performer) + walk.Direction) is Character blocker)
                world.RevealTo(performer, blocker);
            HandleInvalidAction(performer, action, actionValidationResult, world, eventBag);
            return;
        }

        performer.PerformAction(action, world, eventBag);
        world.UpdatePlayerDiscoveries(eventBag);
    }

    /// <summary>
    /// Gives the turn to the next character if this one's is over: it passed, or it left the map.
    /// </summary>
    /// <returns>Whether the turn was over.</returns>
    public bool EndTurn(Character character, World world, EventBag eventBag)
    {
        if (character.TurnState is TurnState.EndingTurn)
        {
            character.EndTurn(world, eventBag);
            AdvanceTurn(world, eventBag);
            if (!world.CurrentMap.InhabitantExists(character))
                world.UpdatePlayerDiscoveries(eventBag);
            return true;
        }

        if (!world.CurrentMap.InhabitantExists(character))
        {
            //The character died because of its own action, so there is no turn to end.
            AdvanceTurn(world, eventBag);
            return true;
        }

        return false;
    }

    private static void AdvanceTurn(World world, EventBag eventBag)
    {
        world.AdvanceTurn(eventBag);
    }

    private void HandleInvalidAction(Character performer, CharacterAction action, ActionResult result, World world, EventBag eventBag)
    {
        OnInvalidActionResult?.Invoke(performer, action, result);

        //The player is asked again for a new action, but an NPC could keep choosing the same invalid action
        //forever and freeze the engine loop, so its turn is skipped instead.
        if (performer is PlayerCharacter)
            return;

        _logger.Warning($"NPC '{performer.Name}' ({performer.Id}) skipped its turn because its action was invalid. Action: {DescribeAction(action)}. Result: {result}");
        performer.Pass(world, eventBag);
    }

    private static string DescribeAction(CharacterAction action)
    {
        IEnumerable<string> properties = action.GetType()
                                               .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                               .Select(x => $"{x.Name} = {x.GetValue(action)}");

        return $"{action.GetType().Name} {{ {string.Join(", ", properties)} }}";
    }
}
