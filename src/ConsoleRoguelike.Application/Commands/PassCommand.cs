using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.Commands;

public class PassCommand : Command
{


    public CharacterAction GetAction(Character performer, GameState gameState)
    {
        return new PassAction();
    }

}