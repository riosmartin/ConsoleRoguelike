using ConsoleRoguelike.Demo.Tests.Fixtures;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// The real generated world captured and restored (<see cref="World.CaptureState"/>, <see cref="World.RestoreState"/>).
/// </summary>
public class WorldStateTests
{
    private readonly World _world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo" });

    private World Restore(WorldState state)
    {
        return World.RestoreState(state, _world.Properties);
    }

    private static void PlayRounds(World world, int rounds)
    {
        GameEngine engine = new GameEngine(world);
        EventBag eventBag = new EventBag();
        for (int i = 0; i < rounds * world.Players.Count; i++)
        {
            engine.Next(eventBag);
            if (world.CurrentCharacter() is PlayerCharacter player)
                player.SetNextAction(new PassAction());
        }
    }

    [Fact]
    public void GeneratedWorld_RestoredAndCapturedAgain_IsTheSame()
    {
        WorldState state = _world.CaptureState();

        World restored = Restore(state);

        CapturedStates.AssertEqual(state, restored.CaptureState());
    }

    [Fact]
    public void GeneratedWorld_CapturesEveryMapAndWhatIsOnThem()
    {
        WorldState state = _world.CaptureState();

        //Lindernix, the castle, 8 forests and their 8 caverns.
        Assert.Equal(18, state.Maps.Count);
        Assert.Equal(_world.CurrentMap.Id, state.CurrentMapId);
        Assert.Equal(_world.Players.Select(x => x.Id), state.Players);
        Assert.All(state.Maps.SelectMany(x => x.Inhabitants), x => Assert.Contains(state.Entities, entity => entity.Id == x.Id));
    }

    [Fact]
    public void RestoredWorld_IsTheSameGame()
    {
        PlayRounds(_world, 20);
        WorldState state = _world.CaptureState();

        World restored = Restore(state);

        Assert.Equal(_world.CurrentRound, restored.CurrentRound);
        Assert.Equal(_world.CurrentCharacter().Id, restored.CurrentCharacter().Id);
        Assert.Equal(_world.CurrentMap.Id, restored.CurrentMap.Id);
        Assert.Equal(_world.CurrentMap.Inhabitants.Count, restored.CurrentMap.Inhabitants.Count);
        Assert.All(_world.CurrentMap.Inhabitants.Values, x => Assert.Equal(x.Position, restored.CurrentMap.Inhabitants[x.Object.Id].Position));
        Assert.Equal(_world.CurrentMap.ItemContainers.Keys.OrderBy(x => x.X).ThenBy(x => x.Y), restored.CurrentMap.ItemContainers.Keys.OrderBy(x => x.X).ThenBy(x => x.Y));
        Assert.Equal(_world.CurrentMap.GetVisibility(_world.CurrentMap.GetInhabitantPosition(_world.Players[0])), restored.CurrentMap.GetVisibility(restored.CurrentMap.GetInhabitantPosition(restored.Players[0])));
        CapturedStates.AssertEqual(state, restored.CaptureState());
    }

    [Fact]
    public void RestoredWorld_CanBePlayed()
    {
        World restored = Restore(_world.CaptureState());
        GameEngine engine = new GameEngine(restored);
        List<CharacterAction> invalidActions = new List<CharacterAction>();
        engine.OnInvalidActionResult += (_, action, _) => invalidActions.Add(action);

        PlayRounds(restored, 30);

        Assert.DoesNotContain(invalidActions, x => x is not WalkAction);
        Assert.True(restored.CurrentRound >= 29);
    }

    [Fact]
    public void FactionHostilityAndDeadPlayers_AreRestored()
    {
        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        PlayerCharacter dead = _world.Players[1];
        dead.AlterResourceCurrentValue(CharacterResource.Hp, -1000, new EventBag());
        dead.Die(_world, new EventBag());

        World restored = Restore(_world.CaptureState());

        Assert.True(restored.IsFactionHostileTo(CharacterFaction.Citizen, CharacterFaction.Player));
        Assert.True(restored.Players[1].IsDead);
        Headstone headstone = restored.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Headstone>().Single();
        Assert.Same(restored.Players[1], headstone.Player);
    }
}
