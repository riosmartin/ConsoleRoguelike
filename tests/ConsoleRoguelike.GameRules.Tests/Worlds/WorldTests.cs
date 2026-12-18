using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.Tests.Worlds;

public class WorldTests
{
    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestCreature _first = new TestCreature("First");
    private readonly TestCreature _second = new TestCreature("Second");

    private World CreateWorld(params Character[] characters)
    {
        World world = new World(new List<PlayerCharacter> { _hero }, new WorldProperties(new CharacterAbilities(new Dictionary<Type, CharacterAbility>()),
                                                           new ItemEnchantments(new List<ItemEnchantment>()),
                                                           new List<Type>(),
                                                           new Dictionary<Type, HumanoidBlueprint>(), new CraftingRecipes(Array.Empty<Recipe>())));
        TileMap map = new TileMap(new Tile[5, 5]);
        for (int i = 0; i < characters.Length; i++)
        {
            map.AddInhabitant(characters[i], new Point(i, 0));
        }
        world.SetMap(map);
        world.Initialize();
        return world;
    }

    [Fact]
    public void Initialize_QueuesTheMapCharactersInOrder()
    {
        World world = CreateWorld(_first, _second, _hero);

        Assert.Same(_first, world.CurrentCharacter());
        Assert.Equal(0, world.CurrentRound);
    }

    [Fact]
    public void AdvanceTurn_GoesThroughEveryCharacterAndCountsRounds()
    {
        World world = CreateWorld(_first, _second, _hero);

        world.AdvanceTurn();
        Assert.Same(_second, world.CurrentCharacter());
        world.AdvanceTurn();
        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(0, world.CurrentRound);

        world.AdvanceTurn();
        Assert.Same(_first, world.CurrentCharacter());
        Assert.Equal(1, world.CurrentRound);
    }

    [Fact]
    public void RemoveCharacter_RemovesItFromTheMapAndTheTurnOrder()
    {
        World world = CreateWorld(_first, _second, _hero);

        world.RemoveCharacter(_second);
        world.AdvanceTurn();

        Assert.False(world.CurrentMap.InhabitantExists(_second));
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void RemoveCharacter_CurrentCharacter_ItsFollowerPlaysNext()
    {
        World world = CreateWorld(_first, _second, _hero);

        world.RemoveCharacter(_first);
        world.AdvanceTurn();

        Assert.Same(_second, world.CurrentCharacter());
        Assert.Equal(0, world.CurrentRound);
    }

    [Fact]
    public void RemoveCharacter_CurrentLastCharacter_TheFirstPlaysNextInANewRound()
    {
        World world = CreateWorld(_first, _hero, _second);
        world.AdvanceTurn();
        world.AdvanceTurn();

        world.RemoveCharacter(_second);
        world.AdvanceTurn();

        Assert.Same(_first, world.CurrentCharacter());
        Assert.Equal(1, world.CurrentRound);
    }

    [Fact]
    public void Initialize_ShowsWhatTheHeroSees()
    {
        World world = new TestWorldBuilder().WithSize(20, 1).WithHero(_hero, new Point(0, 0)).Build();

        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(BaseCharacter.BaseVisionRange, 0)));
        Assert.Equal(TileVisibility.Hidden, world.CurrentMap.GetVisibility(new Point(BaseCharacter.BaseVisionRange + 1, 0)));
    }

    [Fact]
    public void UpdatePlayerDiscoveries_UsesIndividualVisibilityAndCountsEachCharacterOnce()
    {
        TestPlayer otherPlayer = new TestPlayer();
        World world = new TestWorldBuilder().WithSize(20, 3).WithHero(_hero, new Point(0, 1))
                                            .WithPlayer(otherPlayer, new Point(15, 1)).WithInhabitant(_first, new Point(14, 1)).Build();
        EventBag events = new EventBag();

        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(14, 1)));
        world.UpdatePlayerDiscoveries(events);
        Assert.Equal(0, _hero.GetBaseSkill(CharacterSkill.Perception));
        Assert.Equal(16, SkillExperience.CurrentXp(otherPlayer.GetBaseSkill(CharacterSkill.Perception)));

        world.CurrentMap.MoveInhabitant(_first, new Point(5, 1));
        world.UpdatePlayerDiscoveries(events);
        world.CurrentMap.MoveInhabitant(_first, new Point(14, 1));
        world.UpdatePlayerDiscoveries(events);
        world.CurrentMap.MoveInhabitant(_first, new Point(5, 1));
        world.UpdatePlayerDiscoveries(events);

        Assert.Equal(16, SkillExperience.CurrentXp(_hero.GetBaseSkill(CharacterSkill.Perception)));
        Assert.Equal(16, SkillExperience.CurrentXp(otherPlayer.GetBaseSkill(CharacterSkill.Perception)));
        Assert.Equal(2, events.Events.OfType<CharacterSkillXpChangedEvent>().Count());
    }

    [Fact]
    public void GameEngine_InitialSight_TrainsBeforeThePlayerActs()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithInhabitant(_first, new Point(2, 1)).Build();
        GameEngine engine = new GameEngine(world);
        EventBag events = new EventBag();

        engine.Next(events);
        engine.Next(events);

        Assert.Equal(16, SkillExperience.CurrentXp(_hero.GetBaseSkill(CharacterSkill.Perception)));
        Assert.Single(events.Events.OfType<CharacterSkillXpChangedEvent>());
    }

    [Fact]
    public void UpdateVisibility_HeroNotOnTheMap_KeepsTheLastView()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithInhabitant(_first, new Point(5, 5)).Build();
        world.RemoveCharacter(_hero);

        world.UpdateVisibility();

        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(1, 1)));
    }

    [Fact]
    public void CanSee_DependsOnTheVisionRangeOfTheCharacterAndOnWhatBlocksIt()
    {
        World world = new TestWorldBuilder().WithSize(20, 3)
                                            .WithHero(_hero, new Point(19, 2))
                                            .WithInhabitant(_first, new Point(0, 0))
                                            .WithTile(new Point(0, 1), Tile.StoneWall)
                                            .Build();

        Assert.True(world.CanSee(_first, new Point(0, 0)));
        Assert.True(world.CanSee(_first, new Point(6, 0)));
        Assert.False(world.CanSee(_first, new Point(7, 0)));
        Assert.True(world.CanSee(_first, new Point(0, 1)));
        Assert.False(world.CanSee(_first, new Point(0, 2)));
        Assert.False(world.CanSee(_first, new Point(-1, 0)));

        _first.AlterStat(CharacterStat.VisionRange, 1, new EventBag());

        Assert.True(world.CanSee(_first, new Point(7, 0)));
    }

    [Fact]
    public void GetVisibleCharacters_ReturnsTheOtherCharactersInSight()
    {
        TestCreature hidden = new TestCreature("Behind the wall");
        World world = new TestWorldBuilder().WithSize(20, 3)
                                            .WithHero(_hero, new Point(6, 0))
                                            .WithInhabitant(_first, new Point(0, 0))
                                            .WithInhabitant(_second, new Point(7, 0))
                                            .WithInhabitant(hidden, new Point(0, 2))
                                            .WithInhabitant(new StaticInhabitant(), new Point(1, 0))
                                            .WithTile(new Point(0, 1), Tile.StoneWall)
                                            .Build();

        Assert.Equal(new Character[] { _hero }, world.GetVisibleCharacters(_first));

        _first.AlterStat(CharacterStat.VisionRange, 1, new EventBag());

        Assert.Equal(new Character[] { _hero, _second }, world.GetVisibleCharacters(_first));
    }

    [Fact]
    public void GetVisibleCharacters_NobodyInSight_ReturnsNone()
    {
        World world = new TestWorldBuilder().WithInhabitant(_first, new Point(1, 1)).Build();

        Assert.Empty(world.GetVisibleCharacters(_first));
    }

    [Fact]
    public void MovePlayersFirst_WhenARoundIsAboutToStart_RotatesTheQueue()
    {
        TestPlayer player = new TestPlayer();
        TestCreature creature = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(creature, new Point(1, 1)).WithHero(player, new Point(2, 2)).Build();

        world.MovePlayersFirst();

        Assert.Same(player, world.CurrentCharacter());
    }

    [Fact]
    public void MovePlayersFirst_AfterTheFirstTurnOfTheRound_ChangesNothing()
    {
        TestCreature first = new TestCreature("First");
        TestCreature second = new TestCreature("Second");
        World world = new TestWorldBuilder().WithInhabitant(first, new Point(1, 1)).WithInhabitant(second, new Point(3, 3)).WithHero(new TestPlayer(), new Point(2, 2)).Build();
        world.AdvanceTurn();

        world.MovePlayersFirst();

        Assert.Same(second, world.CurrentCharacter());
    }

    [Fact]
    public void MovePlayersFirst_DuringTheFirstTurnOfTheRound_ChangesNothing()
    {
        TestCreature creature = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(creature, new Point(1, 1)).WithHero(new TestPlayer(), new Point(2, 2)).Build();
        creature.StartTurn(world, new EventBag());

        world.MovePlayersFirst();

        Assert.Same(creature, world.CurrentCharacter());
    }

    [Fact]
    public void UpdateVisibility_ATileChanges_ComputesItAgain()
    {
        World world = new TestWorldBuilder().WithSize(10, 1).WithHero(_hero, new Point(0, 0)).WithTile(new Point(2, 0), Tile.StoneWall).Build();
        Assert.Equal(TileVisibility.Hidden, world.CurrentMap.GetVisibility(new Point(3, 0)));

        world.CurrentMap.SetTile(2, 0, Tile.StoneFloor);
        world.UpdateVisibility();

        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(3, 0)));
    }

    [Fact]
    public void UpdateVisibility_TheMapsVisibilityChangedElsewhere_ComputesItAgain()
    {
        World world = new TestWorldBuilder().WithSize(10, 1).WithHero(_hero, new Point(0, 0)).Build();
        world.CurrentMap.SetVisibleTiles(new HashSet<Point>());

        world.UpdateVisibility();

        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(0, 0)));
    }

    [Fact]
    public void CanSee_AfterTheCharacterMoves_SeesFromItsNewPosition()
    {
        World world = new TestWorldBuilder().WithSize(20, 1).WithHero(_hero, new Point(19, 0)).WithInhabitant(_first, new Point(0, 0)).Build();
        Assert.False(world.CanSee(_first, new Point(10, 0)));

        world.CurrentMap.MoveInhabitant(_first, new Point(8, 0));

        Assert.True(world.CanSee(_first, new Point(10, 0)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void SetSpeed_OutOfTheSpeeds_Throws(int speed)
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();

        Assert.Throws<ArgumentOutOfRangeException>(() => world.SetSpeed(speed));
        Assert.Equal(GameSpeed.Fastest, world.Speed);
    }
}
