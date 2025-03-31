using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters;

public interface CharacterTurnReactor
{
    public void OnCharacterTurnStarted(Character character, int currentRound, EventBag eventBag);
    public void OnCharacterTurnEnded(Character character, int currentRound, EventBag eventBag);
}