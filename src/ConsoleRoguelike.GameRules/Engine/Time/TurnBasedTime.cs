using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Engine.Time;

/// <summary>
/// Time passes when the players act: each one is waited for on its turn, and the clock changes nothing.
/// </summary>
public class TurnBasedTime : TimeSystem
{
    public TimeMode Mode => TimeMode.TurnBased;

    public bool ReplacesActions => false;

    public bool UsesClock => false;

    public bool CanAct(World world, PlayerCharacter player)
    {
        PlayerCharacter awaitedPlayer = GetAwaitedPlayer(world);
        return awaitedPlayer is not null && awaitedPlayer.Id == player.Id;
    }

    public PlayerCharacter GetAwaitedPlayer(World world)
    {
        //Checked first: once every player is dead there may be nobody left in the queue.
        if (world.AllPlayersDead)
            return null;

        return world.CurrentCharacter() is PlayerCharacter { TurnState: TurnState.PlayingTurn } player ? player : null;
    }

    /// <summary>
    /// Nothing chosen before pausing is performed after, and a player is the next to act, so the NPCs don't move when pausing.
    /// </summary>
    public void Enter(World world)
    {
        foreach (PlayerCharacter player in world.Players)
        {
            player.SetNextAction(null);
        }
        world.MovePlayersFirst();
    }

    /// <summary>
    /// Plays turns, however many they are, until a player has to choose an action or the map changes. Once every player is dead
    /// the game is over and nothing else is played. Without a living player in the map to wait for, it plays one round.
    /// </summary>
    /// <returns>Whether anything was played: a turn started or ended, or an action was taken, even if it turned out to be invalid.</returns>
    public bool Next(World world, TurnProcessor processor, EventBag eventBag)
    {
        bool played = false;
        int firstRound = world.CurrentRound;
        while (!world.AllPlayersDead)
        {
            if (world.CurrentRound > firstRound && !world.GetLivingPlayers().Any())
                return played;

            Character currentCharacter = world.CurrentCharacter();
            played |= processor.StartTurn(currentCharacter, world, eventBag);

            while (currentCharacter.TurnState is TurnState.PlayingTurn && !world.AllPlayersDead && world.CurrentMap.InhabitantExists(currentCharacter))
            {
                CharacterAction action = currentCharacter.GetAction(world);

                if (action is null)
                    return played;

                played = true;
                TileMap map = world.CurrentMap;
                processor.ExecuteAction(currentCharacter, action, world, eventBag);
                if (eventBag.Rested)
                    return true;

                //The new map has to be presented as it is now, before anyone else acts on it. The turn continues on the next call.
                if (world.CurrentMap != map)
                    return true;
            }

            played |= processor.EndTurn(currentCharacter, world, eventBag);
        }

        return played;
    }

    public bool Tick(World world, TurnProcessor processor, EventBag eventBag)
    {
        return false;
    }
}
