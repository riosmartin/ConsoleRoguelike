using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Maps;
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
        Point targetPosition = world.CurrentMap.GetInhabitantPosition(rootScreen.Session.Hero) + _delta;
        TileInhabitant tileInhabitant = world.CurrentMap.GetInhabitantAt(targetPosition);
        if (tileInhabitant is Character hidden && !world.IsVisibleToParty(hidden)) tileInhabitant = null;
        if (tileInhabitant is not null)
        {
            if (tileInhabitant is ConsoleRoguelike.Demo.Inhabitants.Camping.DeployedTent tent)
            {
                rootScreen.MainScreen.SetState(new TentState(rootScreen.MainScreen, world, rootScreen, tent));
            }
            else if (tileInhabitant is Signpost signpost)
            {
                rootScreen.Session.SubmitAction(new ReadSignpostAction(signpost));
            } 
            else if (tileInhabitant is MapBoard mapBoard)
            {
                rootScreen.OpenMapBoardScreen(mapBoard);
            }
            else if (tileInhabitant is BankVault vault)
            {
                rootScreen.OpenVault(vault);
            }
            else if (tileInhabitant is Headstone headstone)
            {
                rootScreen.Session.SubmitAction(new ResurrectAction(headstone));
            }
            else if (tileInhabitant is Character enemy && IsHostileToHero(enemy, rootScreen.Session.Hero, world))
            {
                rootScreen.Session.SubmitAction(new MeleeAttackAction(targetPosition, tileInhabitant));
            }
            else if (tileInhabitant is TownCrier crier && crier.RefusesToTalk(rootScreen.Session.Hero, world))
            {
                rootScreen.PrintTalkRefused(crier);
            }
            else if (tileInhabitant is Character character && character.Conversation is not null)
            {
                rootScreen.MainScreen.SetState(new DialogState(rootScreen.MainScreen, world, rootScreen, character));
            }
            else if (tileInhabitant is Character peaceful)
            {
                //Walking only attacks hostile characters. Attacking anyone else has to be explicit (AttackState).
                rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-character-in-the-way", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(peaceful))));
            }
            else if (tileInhabitant is Campfire campfire)
            {
                //Putting it out has to be explicit (AttackState), or bumping into it would.
                rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-character-in-the-way", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(campfire))));
            }
            else if (tileInhabitant is ResourceNode)
            {
                rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-gather-hint"));
            }
            else if (tileInhabitant is Attackable)
            {
                rootScreen.Session.SubmitAction(new MeleeAttackAction(targetPosition, tileInhabitant));
            }
            return;
        }

        rootScreen.Session.SubmitAction(new WalkAction(_delta));
    }

    /// <summary>
    /// The character belongs to one of the hero's enemy factions, or it is hostile to the hero: it has the hero's faction as an enemy,
    /// it is personally hostile to the hero, or it follows a faction hostile to the hero (as guards do).
    /// </summary>
    private static bool IsHostileToHero(Character character, PlayerCharacter hero, World world)
    {
        return hero.IsEnemy(character) || character.IsHostileTo(hero, world);
    }
}
