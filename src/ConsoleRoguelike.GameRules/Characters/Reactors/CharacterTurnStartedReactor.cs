using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Reactors;

public interface CharacterTurnStartedReactor
{
    public void OnCharacterTurnStarted(Character character, World world, EventBag eventBag);
}