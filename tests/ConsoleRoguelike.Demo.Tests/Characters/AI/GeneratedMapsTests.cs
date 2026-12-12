using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.Demo.Worlds.MapGenerators;
using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

/// <summary>
/// NPCs playing many rounds on real generated maps through the <see cref="GameEngine"/>.
/// </summary>
public class GeneratedMapsTests
{
    private const int Width = 128;
    private const int Height = 64;

    private static void AssertBanditsPlayWithoutInvalidActions(MapGenerator generator)
    {
        TileMap map = generator.Generate();
        //Nobody attacks the hero, so the game doesn't end before all the rounds are played.
        Hero hero = TestCharacters.CreateHero();
        hero.RemoveFaction(CharacterFaction.Player);
        List<Bandit> bandits = Enumerable.Range(0, 10).Select(_ => new Bandit(Guid.NewGuid(), "Bandit")).ToList();
        List<Character> characters = new List<Character>(bandits) { hero };
        characters.AddRange(Enumerable.Range(0, 10).Select(_ => TestCharacters.CreateCitizen()));
        foreach (Character character in characters)
        {
            map.AddInhabitant(character, map.GetRandomTilePosition(x => x.IsWalkable(), x => !map.IsOccupied(x)));
        }
        World world = new TestWorldBuilder().WithHero(hero).Build();
        world.SetMap(map);
        world.Initialize();
        GameEngine engine = new GameEngine(world);
        List<CharacterAction> invalidActions = new List<CharacterAction>();
        engine.OnInvalidActionResult += (_, action, _) => invalidActions.Add(action);
        EventBag eventBag = new EventBag();

        for (int i = 0; i < 200; i++)
        {
            hero.SetNextAction(new PassAction());
            engine.Next(eventBag);
        }

        Assert.Empty(invalidActions);
        Assert.Equal(200, world.CurrentRound);
        Assert.All(bandits, x => Assert.Contains(eventBag.Events.OfType<CharacterWalkedEvent>(), walked => walked.Character == x));
        Assert.DoesNotContain(eventBag.Events.OfType<MeleeAttackEvent>(), x => x.Target is Bandit);
        Assert.Equal(10, map.Inhabitants.Values.Count(x => x.Object is Bandit));
    }

    [Fact]
    public void Forest_BanditsPlayWithoutInvalidActions()
    {
        AssertBanditsPlayWithoutInvalidActions(new ForestMapGenerator(Width, Height, new Random(1), Enum.GetValues<MapBorder>()));
    }

    [Fact]
    public void Cavern_BanditsPlayWithoutInvalidActions()
    {
        AssertBanditsPlayWithoutInvalidActions(new CavernMapGenerator(Width, Height, new Random(1)));
    }

    [Fact]
    public void Castle_BanditsPlayWithoutInvalidActions()
    {
        AssertBanditsPlayWithoutInvalidActions(new CastleMapGenerator(Width, Height, new Random(1)));
    }
}
