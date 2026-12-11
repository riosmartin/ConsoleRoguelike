using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared.Logging;
using System.Reflection;

namespace ConsoleRoguelike.GameRules.Engine;

public class GameEngine
{
    public delegate void OnInvalidActionResultNotification(CharacterAction action, ActionResult actionResult);
    public event OnInvalidActionResultNotification OnInvalidActionResult;
    public World World { get; private set; }

    private readonly Logger _logger;

    public GameEngine(World world) : this(world, new NullLogger())
    {

    }

    public GameEngine(World world, Logger logger)
    {
        World = world;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Next(EventBag eventBag)
    {
        int iterations = 0;
        while(iterations++ < 50)
        {
            Character currentCharacter = World.CurrentCharacter();

            if (currentCharacter.TurnState is TurnState.WaitingForTurn)
            {
                currentCharacter.StartTurn(World, eventBag);
            }

            while (currentCharacter.TurnState is TurnState.PlayingTurn)
            {
                if (currentCharacter.GetResourceCurrentValue(CharacterResource.Sp) <= 0)
                {
                    currentCharacter.Pass(World, eventBag);
                    continue;
                }

                CharacterAction action = currentCharacter.GetAction(World);

                if (action is null)
                    return;

                ExecuteAction(currentCharacter, action, eventBag);
            }

            if (currentCharacter.TurnState is TurnState.EndingTurn)
            {
                currentCharacter.EndTurn(World, eventBag);
                World.AdvanceTurn();
            }
        }
        
    }

    private void ExecuteAction(Character performer, CharacterAction action, EventBag eventBag)
    {
        Character currentCharacter = World.CurrentCharacter();

        if (!currentCharacter.HasEnoughResources(action.GetActionCosts(performer)))
        {
            HandleInvalidAction(performer, action, new NotEnoughResourcesResult(), eventBag);
            return;
        }

        ActionResult actionValidationResult = action.Validate(performer, World);
        if (actionValidationResult is not SuccessfulActionResult)
        {
            HandleInvalidAction(performer, action, actionValidationResult, eventBag);
            return;
        }


        currentCharacter.PerformAction(action, World, eventBag);
    }

    private void HandleInvalidAction(Character performer, CharacterAction action, ActionResult result, EventBag eventBag)
    {
        OnInvalidActionResult?.Invoke(action, result);

        //The player is asked again for a new action, but an NPC could keep choosing the same invalid action
        //forever and freeze the engine loop, so its turn is skipped instead.
        if (performer is PlayerCharacter)
            return;

        _logger.Warning($"NPC '{performer.Name}' ({performer.Id}) skipped its turn because its action was invalid. Action: {DescribeAction(action)}. Result: {result}");
        performer.Pass(World, eventBag);
    }

    private static string DescribeAction(CharacterAction action)
    {
        IEnumerable<string> properties = action.GetType()
                                               .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                               .Select(x => $"{x.Name} = {x.GetValue(action)}");

        return $"{action.GetType().Name} {{ {string.Join(", ", properties)} }}";
    }
}
