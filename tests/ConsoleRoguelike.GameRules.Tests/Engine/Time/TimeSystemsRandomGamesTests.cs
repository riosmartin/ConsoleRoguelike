using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.Tests.Engine.Time;

/// <summary>
/// Random games that mix ticks, turns, switches, travels, deaths and resurrections. A seed always plays the same game.
/// </summary>
public class TimeSystemsRandomGamesTests
{
    private const int Games = 5;
    private const int Steps = 120;

    [Fact]
    public void NobodyPlaysTwiceInARound_NothingIsSkipped_AndThePlayersStayTogetherInTheQueue()
    {
        for (int seed = 0; seed < Games; seed++)
        {
            RandomGame game = new RandomGame(seed);
            try
            {
                game.Play(Steps);
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException($"The game of seed {seed} failed", exception);
            }
        }
    }

    private class RandomGame
    {
        private readonly Random _random;
        private readonly EventBag _eventBag = new EventBag();
        private readonly List<TileMap> _maps = new List<TileMap>();
        private readonly List<TurnCountingPlayer> _players;
        private readonly List<TestCreature> _creatures = new List<TestCreature>();
        private readonly World _world;
        private readonly GameEngine _engine;

        //A turn-based travel restarts the queue without counting a round, so counting also starts again there.
        private readonly Dictionary<Guid, int> _turnsBefore = new Dictionary<Guid, int>();
        private readonly HashSet<Guid> _resurrected = new HashSet<Guid>();
        private readonly HashSet<Guid> _npcsPlayed = new HashSet<Guid>();
        private int _playersRound;
        private int _npcsRound;

        public RandomGame(int seed)
        {
            _random = new Random(seed);
            _players = Enumerable.Range(0, _random.Next(1, 5)).Select(x => new TurnCountingPlayer($"Player {x}")).ToList();
            TestWorldBuilder builder = new TestWorldBuilder();
            int creaturesBefore = _random.Next(0, 4);
            for (int i = 0; i < creaturesBefore; i++)
            {
                builder.WithInhabitant(CreateCreature(), new Point(i, 0));
            }
            builder.WithHero(_players[0], new Point(0, 3));
            for (int i = 1; i < _players.Count; i++)
            {
                builder.WithPlayer(_players[i], new Point(i, 3));
            }
            builder.WithInhabitant(CreateCreature(), new Point(5, 0));
            _world = builder.Build();
            _maps.Add(_world.CurrentMap);
            for (int i = 0; i < 2; i++)
            {
                _maps.Add(new TestWorldBuilder().WithInhabitant(CreateCreature(), new Point(7, i)).WithInhabitant(CreateCreature(), new Point(2, i)).Build().CurrentMap);
            }
            _engine = new GameEngine(_world);
            StartCountingPlayers();
        }

        private TestCreature CreateCreature()
        {
            TestCreature creature = new TestCreature($"Creature {_creatures.Count}");
            creature.ActionProvider = world =>
            {
                if (world.CurrentRound != _npcsRound)
                {
                    _npcsPlayed.Clear();
                    _npcsRound = world.CurrentRound;
                }
                Assert.True(_npcsPlayed.Add(creature.Id), $"{creature.Name} played twice in round {world.CurrentRound}");

                if (_random.Next(12) == 0)
                    return new ScriptedAction(effect: (performer, map, eventBag) => KillSomeone(map, eventBag));

                return new PassAction();
            };
            _creatures.Add(creature);
            return creature;
        }

        private void StartCountingPlayers()
        {
            _playersRound = _world.CurrentRound;
            _resurrected.Clear();
            foreach (TurnCountingPlayer player in _players)
            {
                _turnsBefore[player.Id] = player.EndedTurns;
            }
        }

        //The last one is spared, so the games last.
        private void KillSomeone(World world, EventBag eventBag)
        {
            List<PlayerCharacter> living = world.GetLivingPlayers();
            if (living.Count > 1)
                living[_random.Next(living.Count)].Die(world, eventBag);
        }

        private void Travel(Character performer, World world, EventBag eventBag)
        {
            List<TileMap> others = _maps.Where(x => x != world.CurrentMap).ToList();
            world.ChangeMap(others[_random.Next(others.Count)], new Point(4, 5), (PlayerCharacter)performer);
        }

        private void Resurrect(Character performer, World world, EventBag eventBag)
        {
            Headstone headstone = world.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Headstone>().FirstOrDefault();
            if (headstone is null)
                return;

            new ResurrectAction(headstone).Perform(performer, world, eventBag);
            _resurrected.Add(headstone.Player.Id);
        }

        private CharacterAction ChooseAction()
        {
            return _random.Next(10) switch
            {
                0 => new ScriptedAction(consumesTurn: false),
                1 => new ScriptedAction { ValidationResult = new InvalidTargetResult() },
                2 => new PassAction(),
                3 => new ScriptedAction(effect: Travel),
                4 or 5 => new ScriptedAction(effect: Resurrect),
                6 => new ScriptedAction(effect: (performer, world, eventBag) => KillSomeone(world, eventBag)),
                _ => new ScriptedAction(),
            };
        }

        public void Play(int steps)
        {
            _engine.Next(_eventBag);
            for (int step = 0; step < steps && !_world.AllPlayersDead; step++)
            {
                if (_random.Next(8) == 0)
                    Switch();
                else if (_world.TimeMode is TimeMode.Continuous)
                    Tick();
                else
                    TakeTurn();

                CheckTheQueue();
            }
        }

        private void Switch()
        {
            bool toTurnBased = _world.TimeMode is TimeMode.Continuous;
            int npcTurns = _creatures.Sum(x => x.GetActionCalls);

            _engine.SetTimeMode(toTurnBased ? TimeMode.TurnBased : TimeMode.Continuous, _players[0], _eventBag);

            Assert.Equal(npcTurns, _creatures.Sum(x => x.GetActionCalls));
            if (!toTurnBased)
                return;

            Assert.All(_players, x => Assert.False(x.HasNextAction));
            Assert.NotNull(TimeSystems.Get(_world.TimeMode).GetAwaitedPlayer(_world));
        }

        private void Tick()
        {
            foreach (PlayerCharacter player in _world.GetLivingPlayers())
            {
                if (_random.Next(4) > 0)
                    player.SetNextAction(ChooseAction());
            }
            List<TurnCountingPlayer> living = _players.Where(x => !x.IsDead).ToList();
            TileMap map = _world.CurrentMap;
            int round = _world.CurrentRound;

            _engine.Tick(_eventBag);
            bool travelled = _world.CurrentMap != map;
            if (travelled)
                _engine.Next(_eventBag);
            if (_world.AllPlayersDead)
                return;

            Assert.Equal(round + 1, _world.CurrentRound);
            Assert.Equal(0, _world.CaptureProgress().TurnQueue.CurrentIndex);
            foreach (TurnCountingPlayer player in living.Where(x => !x.IsDead && !_resurrected.Contains(x.Id)))
            {
                Assert.Equal(1, player.EndedTurns - _turnsBefore[player.Id]);
            }
            if (!travelled)
                Assert.All(_creatures.Where(x => map.InhabitantExists(x)), x => Assert.Contains(x.Id, _npcsPlayed));
            Assert.All(_world.GetLivingPlayers(), x => Assert.Equal(TurnState.WaitingForTurn, x.TurnState));
            StartCountingPlayers();
        }

        private void TakeTurn()
        {
            PlayerCharacter player = TimeSystems.Get(_world.TimeMode).GetAwaitedPlayer(_world);
            Assert.NotNull(player);
            TileMap map = _world.CurrentMap;

            player.SetNextAction(ChooseAction());
            _engine.Next(_eventBag);
            if (_world.CurrentMap != map)
            {
                StartCountingPlayers();
                _npcsPlayed.Clear();
                _engine.Next(_eventBag);
            }
            if (_world.CurrentRound != _playersRound)
                StartCountingPlayers();
        }

        private void CheckTheQueue()
        {
            List<Guid> queue = _world.CaptureProgress().TurnQueue.Characters.ToList();
            List<Guid> characters = _world.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Select(x => x.Id).ToList();
            Assert.Equal(characters.OrderBy(x => x), queue.OrderBy(x => x));

            List<bool> isPlayer = queue.Select(x => _players.Any(player => player.Id == x)).ToList();
            int groups = Enumerable.Range(0, queue.Count).Count(x => isPlayer[x] && (x == 0 || !isPlayer[x - 1]));
            Assert.True(groups <= 1, "The players aren't contiguous in the queue");
        }
    }
}
