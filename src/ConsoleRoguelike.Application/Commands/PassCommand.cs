using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;

namespace ConsoleRoguelike.Application.Commands;

public class PassCommand : Command
{
    public void Execute(World world, RootScreen rootScreen)
    {
        world.Hero.SetNextAction(new PassAction());
    }
}