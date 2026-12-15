using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// The people of the real city: where its places are, and what they do over many rounds.
/// </summary>
public class LindernixTests
{
    private readonly World _world = new WorldGenerator().Generate();
    private readonly EventBag _eventBag = new EventBag();
    private TileMap Map => _world.CurrentMap;

    private List<(T Character, Point Position)> People<T>()
    {
        return Map.Inhabitants.Values.Where(x => x.Object is T).Select(x => ((T)x.Object, x.Position)).ToList();
    }

    //The floors that are only inside the shops.
    private bool IsInAShop(Point position)
    {
        Rectangle[] shops =
        {
            new Rectangle(new Point(41, 38), new Point(54, 44)),
            new Rectangle(new Point(41, 26), new Point(54, 30)),
            new Rectangle(new Point(73, 26), new Point(86, 30)),
            new Rectangle(new Point(73, 38), new Point(86, 44)),
            new Rectangle(new Point(97, 26), new Point(110, 30)),
            new Rectangle(new Point(97, 38), new Point(114, 42)),
            new Rectangle(new Point(101, 43), new Point(114, 44)),
            new Rectangle(new Point(73, 51), new Point(86, 56)),
        };
        return shops.Any(x => x.Contains(position));
    }

    private bool IsWhereNobodyShouldStand(Point position)
    {
        return Map.GetTile(position) is Tile.Door or Tile.WoodenDoor || Lindernix.Passages.Any(x => x.Contains(position)) || Map.GetTransitionAt(position) is not null;
    }

    [Fact]
    public void GuardPosts_AreTenFreeTilesOutOfTheWay()
    {
        Assert.Equal(10, Lindernix.GuardPosts.Distinct().Count());
        Assert.All(Lindernix.GuardPosts, x =>
        {
            Assert.True(Map.IsWalkable(x), $"{x} can't be stood on");
            Assert.False(IsWhereNobodyShouldStand(x), $"{x} is in the way");
            Assert.False(StrollBehavior.IsNextToADoor(x, Map), $"{x} is next to a door");
        });
    }

    [Fact]
    public void GuardPosts_WithTheRestOfTheObstacles_CloseNoPartOfTheCity()
    {
        HashSet<Point> blocked = Map.Inhabitants.Values.Where(x => x.Object is BaseTrader or Signpost or MapBoard or BankVault or TownCrier).Select(x => x.Position)
                                                       .Concat(Lindernix.GuardPosts).Append(new Point(63, 8)).ToHashSet();
        HashSet<Point> reached = new HashSet<Point> { new Point(8, 34) };
        Queue<Point> pending = new Queue<Point>(reached);
        while (pending.Any())
        {
            foreach (Point next in MapAnalysis.Neighbors(pending.Dequeue()).Where(x => Map.IsWalkable(x) && !blocked.Contains(x)))
            {
                if (reached.Add(next))
                    pending.Enqueue(next);
            }
        }

        Assert.DoesNotContain(MapAnalysis.Positions(Map), x => Map.IsWalkable(x) && !blocked.Contains(x) && !reached.Contains(x));
    }

    [Fact]
    public void Houses_AreTheFourOfTheLayoutWithTheirFurniture()
    {
        Assert.Equal(4, Lindernix.Houses.Count);
        foreach (Rectangle house in Lindernix.Houses)
        {
            foreach (Point position in house.Positions())
            {
                Assert.True(Map.GetTile(position) is Tile.WoodenFloor or Tile.Bed or Tile.Table, $"{position} isn't inside a house");
            }
        }
    }

    [Fact]
    public void EveryPlaceOfTheWalks_HasRoomToPause()
    {
        List<Rectangle> places = Lindernix.PatrolPlaces.Concat(Lindernix.GetStrollPlaces(new Point(11, 8))).ToList();

        Assert.Equal(9 + 5, places.Count);
        foreach (Rectangle place in places)
        {
            int room = 0;
            foreach (Point position in place.Positions())
            {
                if (Map.IsWalkable(position) && !IsWhereNobodyShouldStand(position) && !StrollBehavior.IsNextToADoor(position, Map))
                    room++;
            }
            Assert.True(room >= 4, $"{place} only has room for {room}");
        }
    }

    [Fact]
    public void GetStrollPlaces_WithoutAHome_AreNone()
    {
        Assert.Empty(Lindernix.GetStrollPlaces(Point.None));
    }

    [Fact]
    public void ManyRoundsInPeace_EveryoneWalksWithoutGettingInTheWay()
    {
        PlayerCharacter hero = _world.Players[0];
        List<(SentryGuard Character, Point Position)> sentries = People<SentryGuard>();
        List<Citizen> citizens = People<Citizen>().Select(x => x.Character).ToList();
        List<PatrolGuard> patrols = People<PatrolGuard>().Select(x => x.Character).ToList();
        Dictionary<Guid, Point> previous = new Dictionary<Guid, Point>();
        Dictionary<Guid, int> roundsStill = new Dictionary<Guid, int>();
        Dictionary<Guid, HashSet<int>> placesVisited = patrols.ToDictionary(x => x.Id, _ => new HashSet<int>());
        HashSet<Guid> citizensWhoWentOut = new HashSet<Guid>();
        List<string> problems = new List<string>();
        List<CharacterAction> invalidActions = new List<CharacterAction>();
        GameEngine engine = new GameEngine(_world);
        engine.OnInvalidActionResult += (_, action, _) => invalidActions.Add(action);

        for (int round = 0; round < 500; round++)
        {
            hero.AlterResourceCurrentValue(CharacterResource.Food, 100, _eventBag);
            hero.SetNextAction(new PassAction());
            engine.Next(new EventBag());

            foreach (Character character in citizens.Cast<Character>().Concat(patrols))
            {
                Point position = Map.GetInhabitantPosition(character);
                roundsStill[character.Id] = previous.TryGetValue(character.Id, out Point before) && before == position ? roundsStill[character.Id] + 1 : 0;
                //It can only stay in the way while everyone around it keeps it from moving, and they can leave after its turn in the round.
                if (roundsStill[character.Id] >= 2 && IsWhereNobodyShouldStand(position) && MapAnalysis.Neighbors(position).Any(x => Map.IsWalkable(x) && !Map.IsOccupied(x) && !IsWhereNobodyShouldStand(x)))
                    problems.Add($"{character.GetType().Name} stands in the way at {position} in round {round}");
                if (character is Citizen && IsInAShop(position))
                    problems.Add($"{character.GetType().Name} is in a shop at {position} in round {round}");
                if (Map.GetTransitionAt(position) is not null)
                    problems.Add($"{character.GetType().Name} is on a transition in round {round}");
                if (character is Citizen && !Lindernix.Houses.Any(x => x.Contains(position)))
                    citizensWhoWentOut.Add(character.Id);
                if (character is PatrolGuard)
                {
                    for (int i = 0; i < Lindernix.PatrolPlaces.Count; i++)
                    {
                        if (Lindernix.PatrolPlaces[i].Contains(position))
                            placesVisited[character.Id].Add(i);
                    }
                }
                previous[character.Id] = position;
            }
        }

        Assert.Empty(invalidActions);
        Assert.Empty(problems.Take(5));
        Assert.Equal(15, citizensWhoWentOut.Count);
        Assert.All(placesVisited.Values, x => Assert.True(x.Count >= 2, "A patrol didn't go from one place to another"));
        Assert.All(sentries, x => Assert.Equal(x.Position, Map.GetInhabitantPosition(x.Character)));
    }

    [Theory]
    [InlineData(8, 34)]     //The start
    [InlineData(11, 8)]     //Inside a house
    [InlineData(47, 41)]    //Behind Rickard's counter
    [InlineData(47, 26)]    //Behind Ilvana's
    [InlineData(80, 26)]    //Behind Arbolo's
    [InlineData(79, 41)]    //Behind Crystalys'
    [InlineData(103, 26)]   //Behind Voldo's
    [InlineData(63, 7)]     //Behind the keep, next to the castle's entrance
    [InlineData(49, 12)]    //In a guardroom of the castle
    [InlineData(2, 1)]      //Outside the walls
    [InlineData(101, 53)]   //In a vacant premises
    [InlineData(106, 41)]   //Behind Marla's counter
    [InlineData(83, 56)]    //Next to the vault
    public void WantedPlayer_IsFoundAndAttackedWhereverItIs(int x, int y)
    {
        Point position = new Point(x, y);
        PlayerCharacter hero = _world.Players[0];
        Assert.True(Map.IsWalkable(position), $"{position} can't be stood on");
        if (Map.GetInhabitantPosition(hero) != position)
        {
            TileInhabitant inTheWay = Map.GetInhabitantAt(position);
            if (inTheWay is Character character)
                _world.RemoveCharacter(character);
            Map.MoveInhabitant(hero, position);
        }
        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);
        GameEngine engine = new GameEngine(_world);
        EventBag played = new EventBag();

        for (int round = 0; round < 200 && !played.Events.OfType<MeleeAttackEvent>().Any(evt => evt.Target == hero); round++)
        {
            hero.AlterResourceCurrentValue(CharacterResource.Hp, 100, _eventBag);
            hero.SetNextAction(new PassAction());
            engine.Next(played);
            Assert.DoesNotContain(People<Guard>(), guard => Map.GetTransitionAt(guard.Position) is not null);
        }

        Assert.Contains(played.Events.OfType<MeleeAttackEvent>(), evt => evt.Target == hero);
    }

    [Fact]
    public void TownCrier_HasHisPostWhereTheLevelHasHim_AndStaysThereInPeace()
    {
        (TownCrier tobias, Point position) = Assert.Single(People<TownCrier>());
        Assert.Equal(new Point(63, 38), tobias.Post);
        Assert.Equal(position, tobias.Post);

        GameEngine engine = new GameEngine(_world);
        for (int round = 0; round < 60; round++)
        {
            _world.Players[0].SetNextAction(new PassAction());
            engine.Next(new EventBag());
            Assert.Equal(position, Map.GetInhabitantPosition(tobias));
        }
    }

    [Fact]
    public void BoardPlaces_AreEveryPlaceInsideTheMapAndApartFromEachOther()
    {
        List<Point> points = new List<Point>();
        foreach (CityPlace place in Enum.GetValues<CityPlace>())
        {
            Assert.NotEmpty(Lindernix.BoardPlaces[place]);
            points.AddRange(Lindernix.BoardPlaces[place]);
        }

        Assert.DoesNotContain(points, x => Map.IsOutOfBounds(x));
        //Their numbers take up to two cells of text, which are up to 4 tiles of the board.
        Assert.DoesNotContain(points, x => points.Any(y => y != x && y.Y == x.Y && Math.Abs(y.X - x.X) < 4));
        //As many as there are premises with the signpost.
        Assert.Equal(People<Signpost>().Count(x => x.Character.Message == SignpostMessage.PremisesForRent), Lindernix.BoardPlaces[CityPlace.PremisesForRent].Count);
    }

    [Fact]
    public void IsWanted_OnlyWhileTheCitizensAreHostileToItsFaction()
    {
        PlayerCharacter hero = _world.Players[0];
        Assert.False(Lindernix.IsWanted(hero, _world));

        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        Assert.True(Lindernix.IsWanted(hero, _world));
    }
}
