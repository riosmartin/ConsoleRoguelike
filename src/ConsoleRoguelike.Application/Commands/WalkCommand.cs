using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Trades;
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
            if (tileInhabitant is Signpost signpost)
            {
                world.Hero.SetNextAction(new ReadSignpostAction(signpost));
            } 
            else if (tileInhabitant is TradeStand { Owner: Character owner } && world.CurrentMap.InhabitantExists(owner) && owner.IsHostileTo(world.Hero, world))
            {
                rootScreen.MainScreen.LogScreen.PrintMessage($"{GameIdentities.Instance.TileInhabitantIdentityProvider.GetFullName(owner)} doesn't want to trade with you");
            }
            else if (tileInhabitant is TradeStand tradeStand)
            {
                rootScreen.OpenBuyScreen(tradeStand);
            }
            else if (tileInhabitant is Character enemy && enemy.IsHostileTo(world.Hero, world))
            {
                world.Hero.SetNextAction(new MeleeAttackAction(targetPosition));
            }
            else if (tileInhabitant is Character character && character.Conversation is not null)
            {
                rootScreen.MainScreen.SetState(new DialogState(rootScreen.MainScreen, world, rootScreen, character));
            }
            else if (tileInhabitant is Character ally && world.Hero.Factions.Any(ally.HasFaction))
            {
                //Attacking a peaceful character has to be explicit (AttackState).
                rootScreen.MainScreen.LogScreen.PrintMessage($"{GameIdentities.Instance.TileInhabitantIdentityProvider.GetFullName(ally)} is in your way");
            }
            else if (tileInhabitant is Attackable)
            {
                world.Hero.SetNextAction(new MeleeAttackAction(targetPosition));
            }
            return;
        }

        world.Hero.SetNextAction(new WalkAction(_delta));
    }
}