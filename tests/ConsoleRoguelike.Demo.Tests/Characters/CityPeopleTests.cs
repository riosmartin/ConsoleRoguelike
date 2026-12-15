namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// The kinds of guards and the citizens with a home, each one alone.
/// </summary>
public class CityPeopleTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _hero = TestCharacters.CreateHero();

    public static TheoryData<Type> GuardTypes => new TheoryData<Type> { typeof(Guard), typeof(PatrolGuard), typeof(SentryGuard) };

    private static Guard CreateGuard(Type guardType)
    {
        return (Guard)Activator.CreateInstance(guardType, Guid.NewGuid(), "Tom");
    }

    private World CreateWorldWithAWallBetween(Character character)
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(30, 10).WithInhabitant(character, new Point(2, 2)).WithInhabitant(_hero, new Point(27, 2));
        for (int y = 0; y < 9; y++)
        {
            builder.WithTile(new Point(15, y), Tile.StoneWall);
        }
        return builder.Build();
    }

    [Theory]
    [MemberData(nameof(GuardTypes))]
    public void EveryGuard_HuntsTheWantedPlayersItCannotSee(Type guardType)
    {
        Guard guard = CreateGuard(guardType);
        (guard as SentryGuard)?.AssignPost(new Point(2, 2));
        World world = CreateWorldWithAWallBetween(guard);
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        for (int i = 0; i < 100 && guard.GetAction(world) is WalkAction walk; i++)
        {
            walk.Perform(guard, world, _eventBag);
        }

        Assert.Equal(new Point(27, 2), Assert.IsType<MeleeAttackAction>(guard.GetAction(world)).Target);
    }

    [Theory]
    [MemberData(nameof(GuardTypes))]
    public void EveryGuard_FightsWithoutSteppingOnTransitions(Type guardType)
    {
        Guard guard = CreateGuard(guardType);
        World world = new TestWorldBuilder().WithSize(7, 3).WithInhabitant(guard, new Point(1, 1)).WithInhabitant(_hero, new Point(3, 1)).Build();
        world.CurrentMap.AddTransition(new Point(2, 1), new MapTransition(world.CurrentMap, new Point(0, 0)));
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        Assert.Equal(0, Assert.IsType<WalkAction>(guard.GetAction(world)).Direction.X);
    }

    [Fact]
    public void Guard_Roaming_DoesNotWalkThroughTransitions()
    {
        Guard guard = CreateGuard(typeof(Guard));
        World world = new TestWorldBuilder().WithSize(12, 1).WithInhabitant(guard, new Point(0, 0)).Build();
        world.CurrentMap.AddTransition(new Point(3, 0), new MapTransition(world.CurrentMap, new Point(0, 0)));

        for (int i = 0; i < 20 && guard.GetAction(world) is WalkAction walk; i++)
        {
            walk.Perform(guard, world, _eventBag);
            Assert.InRange(world.CurrentMap.GetInhabitantPosition(guard).X, 0, 2);
        }
    }

    [Fact]
    public void SentryGuard_InPeace_StandsAtItsPost()
    {
        SentryGuard sentry = (SentryGuard)CreateGuard(typeof(SentryGuard));
        sentry.AssignPost(new Point(2, 2));
        World world = CreateWorldWithAWallBetween(sentry);

        for (int i = 0; i < 10; i++)
        {
            Assert.IsType<PassAction>(sentry.GetAction(world));
        }
    }

    [Fact]
    public void SentryGuard_ChasesACriminalAndReturns()
    {
        SentryGuard sentry = (SentryGuard)CreateGuard(typeof(SentryGuard));
        Bandit bandit = new Bandit(Guid.NewGuid(), "Bandit");
        sentry.AssignPost(new Point(2, 0));
        World world = new TestWorldBuilder().WithSize(20, 1).WithInhabitant(sentry, new Point(2, 0)).WithInhabitant(bandit, new Point(5, 0)).Build();
        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(sentry.GetAction(world)).Direction);

        world.CurrentMap.MoveInhabitant(sentry, new Point(4, 0));
        world.RemoveCharacter(bandit);

        Assert.Equal(new Point(-1, 0), Assert.IsType<WalkAction>(sentry.GetAction(world)).Direction);
    }

    [Fact]
    public void SentryGuard_KeepsItsPostWhenRestored()
    {
        SentryGuard sentry = (SentryGuard)CreateGuard(typeof(SentryGuard));
        sentry.AssignPost(new Point(89, 6));

        Assert.Equal(new Point(89, 6), CapturedStates.AssertRoundTrip(sentry).Post);
    }

    [Theory]
    [InlineData(typeof(Citizen))]
    [InlineData(typeof(FemaleCitizen))]
    public void Citizen_KeepsItsHomeWhenRestored(Type citizenType)
    {
        Citizen citizen = (Citizen)Activator.CreateInstance(citizenType, Guid.NewGuid(), "Sam");
        citizen.AssignHome(new Point(11, 8));

        Citizen restored = CapturedStates.AssertRoundTrip(citizen);

        Assert.Equal(new Point(11, 8), restored.Home);
        Assert.IsType(citizenType, restored);
    }

    [Theory]
    [InlineData(typeof(Citizen))]
    [InlineData(typeof(FemaleCitizen))]
    public void CitizenWithAHome_RunsAwayFromItsAttackerInsteadOfStrolling(Type citizenType)
    {
        Citizen citizen = (Citizen)Activator.CreateInstance(citizenType, Guid.NewGuid(), "Sam");
        citizen.AssignHome(new Point(11, 8));
        World world = new TestWorldBuilder().WithSize(30, 1).WithInhabitant(citizen, new Point(15, 0)).WithInhabitant(_hero, new Point(14, 0)).Build();

        citizen.ReceiveAttack(new Attack(_hero, AttackType.Melee, DamageType.True, 1, 100, 0, null), world, _eventBag);

        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(citizen.GetAction(world)).Direction);
    }
}
