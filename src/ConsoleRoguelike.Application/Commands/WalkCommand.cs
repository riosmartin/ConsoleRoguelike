using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Trading;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Commands;

public class WalkCommand : Command
{
    private readonly Point _delta;

    public WalkCommand(Point delta)
    {
        _delta = delta;
    }

    public void Execute(World world, RootScreen rootScreen)
    {
        Point targetPosition = world.CurrentMap.GetInhabitantPosition(world.Hero) + _delta;
        TileInhabitant tileInhabitant = world.CurrentMap.GetInhabitantAt(targetPosition);
        if (tileInhabitant is not null)
        {
            if (tileInhabitant is Bandit bandit)
            {
                world.Hero.SetNextAction(new MeleeAttackAction(targetPosition));
            }
            else if (tileInhabitant is Trader trader)
            {
                rootScreen.OpenBuyScreen(trader);
            } else if (tileInhabitant is Attackable)
            {
                world.Hero.SetNextAction(new MeleeAttackAction(targetPosition));
            }
            return;
        }

        world.Hero.SetNextAction(new WalkAction(_delta));
    }
}