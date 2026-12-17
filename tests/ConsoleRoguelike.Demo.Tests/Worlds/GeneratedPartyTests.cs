using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// What continuous time and travelling rely on from a generated world, with the largest party.
/// </summary>
public class GeneratedPartyTests
{
    private const int BorderSampleDistance = 16;

    private readonly World _world = new WorldGenerator().Generate(new List<string> { "Ana", "Bo", "Cy", "Dan", "Eli", "Fay", "Gus", "Hal" });

    [Fact]
    public void ThePlayers_AreContiguousInTheQueue_AndATickPutsThemFirst()
    {
        List<Guid> players = _world.Players.Select(x => x.Id).ToList();
        List<Guid> queue = _world.CaptureProgress().TurnQueue.Characters.ToList();
        int first = queue.FindIndex(players.Contains);
        Assert.Equal(players.OrderBy(x => x), queue.GetRange(first, players.Count).OrderBy(x => x));

        _world.SetTimeMode(TimeMode.Continuous);
        new GameEngine(_world).Tick(new EventBag());

        List<Guid> rotated = _world.CaptureProgress().TurnQueue.Characters.ToList();
        List<Guid> living = _world.GetLivingPlayers().Select(x => x.Id).ToList();
        Assert.Equal(living.OrderBy(x => x), rotated.GetRange(0, living.Count).OrderBy(x => x));
    }

    [Fact]
    public void ThroughEveryEntranceAndAlongTheBordersOfEveryMap_NoCompanionLandsNextToAnExit()
    {
        List<TileMap> maps = new List<TileMap> { _world.CurrentMap };
        for (int i = 0; i < maps.Count; i++)
        {
            IEnumerable<TileMap> reached = maps[i].Transitions.Values.Select(x => x.DestinationMap).Concat(maps[i].BorderingMaps.Values);
            maps.AddRange(reached.Distinct().Where(x => !maps.Contains(x)).ToList());
        }

        List<(TileMap From, MapTransition Arrival)> arrivals = new List<(TileMap, MapTransition)>();
        foreach (TileMap map in maps)
        {
            arrivals.AddRange(map.Transitions.Values.Where(x => x.DestinationMap != map).Select(x => (map, x)));
            foreach (MapBorder border in map.BorderingMaps.Keys)
            {
                bool horizontal = border is MapBorder.North or MapBorder.South;
                for (int i = 1; i < (horizontal ? map.Width : map.Height); i += BorderSampleDistance)
                {
                    Point position = horizontal ? new Point(i, border is MapBorder.North ? 0 : map.Height - 1)
                                                : new Point(border is MapBorder.West ? 0 : map.Width - 1, i);
                    if (map.GetBorderTransition(position, border) is { } transition)
                        arrivals.Add((map, transition));
                }
            }
        }
        Assert.NotEmpty(arrivals);

        PlayerCharacter traveller = _world.Players[0];
        foreach ((TileMap from, MapTransition arrival) in arrivals)
        {
            if (_world.CurrentMap != from)
                _world.ChangeMap(from, from.GetRandomTilePosition(x => x.IsWalkable()), traveller);

            _world.ChangeMap(arrival.DestinationMap, arrival.DestinationPosition, traveller);

            Assert.All(_world.Players.Skip(1), x => Assert.False(_world.CurrentMap.IsNextToExit(_world.CurrentMap.GetInhabitantPosition(x))));
        }
    }
}
