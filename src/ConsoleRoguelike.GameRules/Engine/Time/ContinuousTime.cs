using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Engine.Time;

/// <summary>
/// Time passes with the clock: each tick is a round of the turn queue that waits for nobody. Every character gets one action, and
/// its turn ends whatever became of it.
/// </summary>
public class ContinuousTime : TimeSystem
{
    public TimeMode Mode => TimeMode.Continuous;

    public bool ReplacesActions => true;

    public bool UsesClock => true;

    public bool CanAct(World world, PlayerCharacter player)
    {
        return !player.IsDead;
    }

    public PlayerCharacter GetAwaitedPlayer(World world)
    {
        return null;
    }

    //The queue stays as it was left: the first tick only plays the rest of the round.
    public void Enter(World world)
    {

    }

    /// <summary>
    /// Finishes the tick that travelling interrupted: the turns of the traveller and of the players who hadn't played end without
    /// their actions, which were meant for the previous map, and the next round starts.
    /// </summary>
    /// <returns>Whether there was a tick to finish.</returns>
    public bool Next(World world, TurnProcessor processor, EventBag eventBag)
    {
        //Between ticks, only a traveller can have a turn waiting to end.
        if (world.AllPlayersDead || world.CurrentCharacter() is not PlayerCharacter { TurnState: TurnState.EndingTurn })
            return false;

        //Those players are the only ones whose turn started (Tick).
        foreach (PlayerCharacter player in world.GetLivingPlayers().Where(x => x.TurnState is not TurnState.WaitingForTurn))
        {
            player.Pass(world, eventBag);
            player.EndTurn(world, eventBag);
        }

        world.StartNextRound(eventBag);
        return true;
    }

    /// <summary>
    /// Plays the rest of the round, the players first when it is a whole one. It stops when the map changes, so the new map is
    /// presented before anyone acts on it, and <see cref="Next"/> finishes it. It also stops once every player is dead.
    /// </summary>
    /// <returns>Whether anything was played.</returns>
    public bool Tick(World world, TurnProcessor processor, EventBag eventBag)
    {
        if (world.AllPlayersDead)
            return false;
        if (Next(world, processor, eventBag))
            return true;

        //A party rest starts before the ordinary tick, including when a later player requested it.
        //An invalid request is reported, and the ordinary tick can still be played.
        foreach (PlayerCharacter player in world.GetLivingPlayers().Where(x => x.HasTimeAdvancingAction))
        {
            processor.StartTurn(player, world, eventBag);
            if (player.TurnState == TurnState.PlayingTurn)
                processor.ExecuteAction(player, player.GetAction(world), world, eventBag);
            if (eventBag.Rested)
                return true;
        }

        world.MovePlayersFirst();
        int round = world.CurrentRound;
        while (!world.AllPlayersDead && world.CurrentRound == round)
        {
            Character currentCharacter = world.CurrentCharacter();
            processor.StartTurn(currentCharacter, world, eventBag);

            CharacterAction action = currentCharacter.TurnState == TurnState.PlayingTurn ? currentCharacter.GetAction(world) : null;
            if (action is not null)
            {
                //Taken before acting, as travelling makes the queue again.
                List<PlayerCharacter> playersLeft = world.GetPlayersAfterCurrent();
                TileMap map = world.CurrentMap;
                processor.ExecuteAction(currentCharacter, action, world, eventBag);
                if (eventBag.Rested)
                    return true;

                if (world.CurrentMap != map)
                {
                    InterruptTick(playersLeft, world, processor, eventBag);
                    return true;
                }
            }

            //The turn ends whether the action consumed it, didn't, was invalid or didn't exist.
            if (world.CurrentMap.InhabitantExists(currentCharacter))
                currentCharacter.Pass(world, eventBag);
            processor.EndTurn(currentCharacter, world, eventBag);
            if (eventBag.PlayerAttacked)
            {
                // The attack has completed. Close the remaining NPC turns without actions so
                // the next player gets a chance to respond before another hostile action.
                while (!world.AllPlayersDead && world.CurrentRound == round && world.CurrentCharacter() is not PlayerCharacter)
                {
                    Character remaining = world.CurrentCharacter();
                    processor.StartTurn(remaining, world, eventBag);
                    if (world.CurrentMap.InhabitantExists(remaining))
                        remaining.Pass(world, eventBag);
                    processor.EndTurn(remaining, world, eventBag);
                }
                return true;
            }
        }

        return true;
    }

    //This system keeps no state, so the turns left are started: that is how Next knows them.
    private static void InterruptTick(List<PlayerCharacter> playersLeft, World world, TurnProcessor processor, EventBag eventBag)
    {
        foreach (PlayerCharacter player in world.Players)
        {
            player.SetNextAction(null);
        }

        foreach (PlayerCharacter player in playersLeft)
        {
            processor.StartTurn(player, world, eventBag);
        }
    }
}
