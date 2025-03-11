using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Engine;

public class GameEngine
{
    public delegate void OnInvalidActionResultNotification(CharacterAction action, ActionResult actionResult);
    public event OnInvalidActionResultNotification OnInvalidActionResult;

    public GameState GameState { get; private set; }


    public GameEngine(GameState gameState)
    {
        GameState = gameState;
    }

    public void Next(EventBag eventBag)
    {
        int iterations = 0;
        while(iterations++ < 50)
        {
            Character currentCharacter = GameState.TurnQueue.Current;

            if (currentCharacter.TurnState is TurnState.WaitingForTurn)
            {
                currentCharacter.StartTurn(GameState, eventBag);
            }

            while (currentCharacter.TurnState is TurnState.PlayingTurn)
            {
                if (currentCharacter.GetResourceCurrentValue(CharacterResource.Sp) <= 0)
                {
                    currentCharacter.Pass(GameState, eventBag);
                    continue;
                }

                CharacterAction action = currentCharacter.GetAction(GameState);

                if (action is null)
                    return;

                ExecuteAction(currentCharacter, action, eventBag);
            }

            if (currentCharacter.TurnState is TurnState.EndingTurn)
            {
                currentCharacter.EndTurn(GameState, eventBag);
                GameState.TurnQueue.Advance();
            }
        }
        
    }

    private void ExecuteAction(Character performer, CharacterAction action, EventBag eventBag)
    {
        Character currentCharacter = GameState.TurnQueue.Current;
        ActionResult actionValidationResult = action.Validate(performer, GameState);
        if (actionValidationResult is not SuccessfulActionResult)
        {
            OnInvalidActionResult?.Invoke(action, actionValidationResult);
            return;
        }


        currentCharacter.PerformAction(action, GameState, eventBag);
    }
}