using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.Application.Commands;

public class WalkCommand : Command
{
    private readonly Point _delta;

    public WalkCommand(Point delta)
    {
        _delta = delta;
    }

    public void Execute(GameState gameState, RootScreen rootScreen)
    {
        Point targetPosition = gameState.CurrentMap.GetInhabitantPosition(gameState.Hero) + _delta;
        TileInhabitant tileInhabitant = gameState.CurrentMap.GetInhabitantAt(targetPosition);
        if (tileInhabitant is not null)
        {
            if (tileInhabitant is TradeStand tradeStand)
            {
                rootScreen.OpenTradeScreen(tradeStand);
            } else if (tileInhabitant is Attackable)
            {
                gameState.Hero.SetNextAction(new MeleeAttackAction(targetPosition));
            }
            return;
        }

        gameState.Hero.SetNextAction(new WalkAction(_delta));
    }
}