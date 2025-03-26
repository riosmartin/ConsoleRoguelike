using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Commands;

public interface Command
{
    void Execute(World world, RootScreen rootScreen);
}