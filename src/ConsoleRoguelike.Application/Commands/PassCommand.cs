using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Commands;

public class PassCommand : Command
{
    public void Execute(World world, RootScreen rootScreen)
    {
        rootScreen.Session.SubmitAction(new PassAction());
    }
}