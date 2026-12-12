using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// A <see cref="Bandit"/> playing whole turns through the real <see cref="GameEngine"/> (its single decisions are covered in <see cref="BanditTests"/>).
/// </summary>
public class BanditTurnsTests
{
    private readonly Bandit _bandit = new Bandit(Guid.NewGuid(), "Bandit");
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Bandit_ChasesTheHeroAcrossTurnsAndAttacksWhenAdjacent()
    {
        World world = new TestWorldBuilder().WithHero(_hero)
                                            .WithInhabitant(_bandit, new Point(2, 2))
                                            .WithInhabitant(_hero, new Point(2, 6))
                                            .Build();
        GameEngine engine = new GameEngine(world);

        engine.Next(_eventBag);
        Assert.Equal(new Point(2, 4), world.CurrentMap.GetInhabitantPosition(_bandit));
        Assert.Same(_hero, world.CurrentCharacter());

        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);
        Assert.Equal(new Point(2, 5), world.CurrentMap.GetInhabitantPosition(_bandit));
        Assert.Equal(100, _hero.GetResourceCurrentValue(CharacterResource.Hp));

        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);
        Assert.Equal(98, _hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(2, _eventBag.Events.OfType<MeleeAttackEvent>().Count(x => x.Attacker == _bandit && x.Target == _hero));
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Bandit_WalksAroundObstaclesTowardsTheHero()
    {
        World world = new TestWorldBuilder().WithHero(_hero)
                                            .WithInhabitant(_bandit, new Point(2, 2))
                                            .WithInhabitant(_hero, new Point(2, 5))
                                            .WithTile(new Point(2, 3), Tile.StoneWall)
                                            .Build();
        GameEngine engine = new GameEngine(world);

        engine.Next(_eventBag);

        Point banditPosition = world.CurrentMap.GetInhabitantPosition(_bandit);
        Assert.NotEqual(new Point(2, 2), banditPosition);
        Assert.True(banditPosition.Distance(new Point(2, 5)) < new Point(2, 2).Distance(new Point(2, 5)));
        Assert.All(_eventBag.Events.OfType<CharacterWalkedEvent>(), x => Assert.NotEqual(new Point(2, 3), x.NewPosition));
    }

    [Fact]
    public void Bandit_HeroOutOfSight_RoamsWithoutAttacking()
    {
        World world = new TestWorldBuilder().WithHero(_hero)
                                            .WithInhabitant(_bandit, new Point(0, 0))
                                            .WithInhabitant(_hero, new Point(14, 14))
                                            .Build();
        GameEngine engine = new GameEngine(world);

        engine.Next(_eventBag);

        Assert.Equal(2, _eventBag.Events.OfType<CharacterWalkedEvent>().Count(x => x.Character == _bandit));
        Assert.Empty(_eventBag.Events.OfType<MeleeAttackEvent>());
    }

    [Fact]
    public void Bandit_HeroLeavesTheMapAndComesBackFarAway_StopsChasingIt()
    {
        //The bandit is in a room whose only way out is closed while the hero is away, so it would wait there if it was still chasing it.
        World world = new TestWorldBuilder().WithSize(20, 1).WithInhabitant(_bandit, new Point(0, 0)).WithInhabitant(_hero, new Point(5, 0)).Build();
        TileMap map = world.CurrentMap;
        GameEngine engine = new GameEngine(world);
        engine.Next(_eventBag);
        Assert.Equal(new Point(2, 0), map.GetInhabitantPosition(_bandit));
        map.SetTile(4, 0, Tile.StoneWall);

        world.ChangeMap(new TileMap(new Tile[5, 5]), new Point(1, 1), world.Players[0]);
        world.ChangeMap(map, new Point(18, 0), world.Players[0]);
        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);

        Assert.NotEqual(new Point(2, 0), map.GetInhabitantPosition(_bandit));
    }
}
