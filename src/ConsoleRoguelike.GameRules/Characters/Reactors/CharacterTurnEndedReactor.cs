using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Reactors;

public interface CharacterTurnEndedReactor
{
    public void OnCharacterTurnEnded(Character character, World world, EventBag eventBag);
}