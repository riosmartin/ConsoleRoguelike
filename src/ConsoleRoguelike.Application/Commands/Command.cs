using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Commands;

public interface Command
{
    void Execute(GameState gameState, RootScreen rootScreen);
}