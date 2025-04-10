using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Engine;

public class GameEngine
{
    public delegate void OnInvalidActionResultNotification(CharacterAction action, ActionResult actionResult);
    public event OnInvalidActionResultNotification OnInvalidActionResult;
    public World World { get; private set; }


    public GameEngine(World world)
    {
        World = world;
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
            OnInvalidActionResult?.Invoke(action, new NotEnoughResourcesResult());
            return;
        }

        ActionResult actionValidationResult = action.Validate(performer, World);
        if (actionValidationResult is not SuccessfulActionResult)
        {
            OnInvalidActionResult?.Invoke(action, actionValidationResult);
            return;
        }


        currentCharacter.PerformAction(action, World, eventBag);
    }
}