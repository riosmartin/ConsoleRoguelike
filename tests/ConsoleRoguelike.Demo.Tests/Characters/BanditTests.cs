namespace ConsoleRoguelike.Demo.Tests.Characters;

public class BanditTests
{
    private static readonly Point BanditPosition = new Point(5, 5);

    private readonly Bandit _bandit = new Bandit(Guid.NewGuid(), "Bandit");
    private readonly Hero _hero = TestCharacters.CreateHero();

    [Fact]
    public void Constructor_AssignsIdNameAndResources()
    {
        Guid id = Guid.NewGuid();

        Bandit bandit = new Bandit(id, "Bob");

        Assert.Equal(id, bandit.Id);
        Assert.Equal("Bob", bandit.Name);
        Assert.Equal(100, bandit.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(60, bandit.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Null(bandit.Conversation);
    }

    [Fact]
    public void GetAction_NoTargetNearby_Roams()
    {
        World world = new TestWorldBuilder().WithHero(_hero).WithInhabitant(_bandit, BanditPosition).Build();

        Assert.IsType<WalkAction>(_bandit.GetAction(world));
    }

    [Fact]
    public void GetAction_HeroAdjacent_AttacksTheHero()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition).WithInhabitant(_hero, new Point(5, 6)).Build();

        MeleeAttackAction action = Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world));

        Assert.Equal(new Point(5, 6), action.Target);
    }

    [Fact]
    public void GetAction_HeroInSight_WalksTowardsTheHero()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition).WithInhabitant(_hero, new Point(5, 9)).Build();

        WalkAction action = Assert.IsType<WalkAction>(_bandit.GetAction(world));

        Assert.Equal(new Point(0, 1), action.Direction);
    }

    [Fact]
    public void GetAction_HeroDiagonal_WalksInsteadOfAttacking()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition).WithInhabitant(_hero, new Point(6, 6)).Build();

        WalkAction action = Assert.IsType<WalkAction>(_bandit.GetAction(world));

        Assert.Contains(action.Direction, new[] { new Point(1, 0), new Point(0, 1) });
    }

    [Fact]
    public void GetAction_HeroOutOfSight_IsIgnored()
    {
        //There is nowhere to roam to, so it would only move to follow the hero.
        World world = new TestWorldBuilder().WithSize(9, 1)
                                            .WithInhabitant(_bandit, new Point(0, 0))
                                            .WithInhabitant(_hero, new Point(7, 0))
                                            .WithTile(new Point(1, 0), Tile.GrassFloor)
                                            .Build();

        Assert.IsType<PassAction>(_bandit.GetAction(world));
    }

    [Fact]
    public void GetAction_NoHeroNearby_WalksTowardsTheNearestCitizen()
    {
        Citizen farCitizen = TestCharacters.CreateCitizen("Far");
        Citizen nearCitizen = TestCharacters.CreateCitizen("Near");
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition)
                                            .WithInhabitant(_hero, new Point(14, 14))
                                            .WithInhabitant(farCitizen, new Point(5, 1))
                                            .WithInhabitant(nearCitizen, new Point(8, 5))
                                            .Build();

        WalkAction action = Assert.IsType<WalkAction>(_bandit.GetAction(world));

        Assert.Equal(new Point(1, 0), action.Direction);
    }

    [Fact]
    public void GetAction_CitizenAdjacent_AttacksTheCitizen()
    {
        World world = new TestWorldBuilder().WithHero(_hero).WithInhabitant(_bandit, BanditPosition).WithInhabitant(TestCharacters.CreateCitizen(), new Point(4, 5)).Build();

        MeleeAttackAction action = Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world));

        Assert.Equal(new Point(4, 5), action.Target);
    }

    [Fact]
    public void GetAction_HeroAndCitizenNearby_AttacksTheNearestOne()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition)
                                            .WithInhabitant(TestCharacters.CreateCitizen(), new Point(4, 5))
                                            .WithInhabitant(_hero, new Point(8, 5))
                                            .Build();

        Assert.Equal(new Point(4, 5), Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world)).Target);
    }

    [Fact]
    public void GetAction_CitizenThatIsAlsoACriminal_IsAttackedForBeingACitizen()
    {
        Citizen accomplice = TestCharacters.CreateCitizen();
        accomplice.AddFaction(CharacterFaction.Criminal);
        World world = new TestWorldBuilder().WithHero(_hero).WithInhabitant(_bandit, BanditPosition).WithInhabitant(accomplice, new Point(4, 5)).Build();

        Assert.Equal(new Point(4, 5), Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world)).Target);
    }

    [Fact]
    public void GetAction_WildAnimal_IsIgnoredUntilItAttacks()
    {
        TestCreature wolf = new TestCreature();
        wolf.AddFaction(CharacterFaction.Wilderness);
        wolf.AddFaction(CharacterFaction.Hunter);
        World world = new TestWorldBuilder().WithHero(_hero).WithInhabitant(_bandit, BanditPosition).WithInhabitant(wolf, new Point(4, 5)).Build();
        Assert.IsType<WalkAction>(_bandit.GetAction(world));

        _bandit.ReceiveAttack(new Attack(wolf, AttackType.Melee, DamageType.True, 1, 100, 0, null), world, new EventBag());

        Assert.Equal(new Point(4, 5), Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world)).Target);
    }

    [Fact]
    public void GetAction_TargetMovedNextToTheBandit_AttacksItsNewPosition()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition).WithInhabitant(_hero, new Point(5, 9)).Build();
        _bandit.GetAction(world);

        world.CurrentMap.MoveInhabitant(_hero, new Point(6, 5));

        MeleeAttackAction action = Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world));
        Assert.Equal(new Point(6, 5), action.Target);
    }

    [Fact]
    public void GetAction_TargetRemoved_LooksForANewTarget()
    {
        Citizen citizen = TestCharacters.CreateCitizen();
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition)
                                            .WithInhabitant(_hero, new Point(5, 6))
                                            .WithInhabitant(citizen, new Point(5, 8))
                                            .Build();
        Assert.IsType<MeleeAttackAction>(_bandit.GetAction(world));

        world.RemoveCharacter(_hero);

        WalkAction action = Assert.IsType<WalkAction>(_bandit.GetAction(world));
        Assert.Equal(new Point(0, 1), action.Direction);
    }

    [Fact]
    public void GetAction_TargetRemovedAndNobodyElse_Roams()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition).WithInhabitant(_hero, new Point(5, 6)).Build();
        _bandit.GetAction(world);

        world.RemoveCharacter(_hero);

        Assert.IsType<WalkAction>(_bandit.GetAction(world));
    }

    [Fact]
    public void GetAction_TargetUnreachable_Roams()
    {
        //The grass can't be walked on, but it doesn't block the view.
        Point heroPosition = new Point(5, 8);
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition)
                                            .WithInhabitant(_hero, heroPosition)
                                            .WithTile(heroPosition + new Point(1, 0), Tile.GrassFloor)
                                            .WithTile(heroPosition + new Point(-1, 0), Tile.GrassFloor)
                                            .WithTile(heroPosition + new Point(0, 1), Tile.GrassFloor)
                                            .WithTile(heroPosition + new Point(0, -1), Tile.GrassFloor)
                                            .Build();

        Assert.Contains(_hero, world.GetVisibleCharacters(_bandit));
        Assert.IsType<WalkAction>(_bandit.GetAction(world));
    }

    [Fact]
    public void GetAction_WalkingIsAValidAction()
    {
        World world = new TestWorldBuilder().WithInhabitant(_bandit, BanditPosition).WithInhabitant(_hero, new Point(5, 9)).Build();

        CharacterAction action = _bandit.GetAction(world);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_bandit, world));
    }
}
