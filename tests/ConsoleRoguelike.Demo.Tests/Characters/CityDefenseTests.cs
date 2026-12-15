using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// How the citizens react: <see cref="Guard"/>, <see cref="Blacksmith"/> and <see cref="Citizen"/>.
/// </summary>
public class CityDefenseTests
{
    private static readonly Point Center = new Point(7, 7);
    private static readonly Point NextToCenter = new Point(8, 7);

    private readonly Guard _guard = new Guard(Guid.NewGuid(), "Guard");
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly EventBag _eventBag = new EventBag();

    private void Attack(Character attacker, Character victim, World world, int damage = 1)
    {
        victim.ReceiveAttack(new Attack(attacker, AttackType.Melee, DamageType.True, damage, 100, 0, null), world, _eventBag);
    }

    private static void AssertAttacks(Character attacker, Character target, World world)
    {
        Assert.Equal(world.CurrentMap.GetInhabitantPosition(target), Assert.IsType<MeleeAttackAction>(attacker.GetAction(world)).Target);
    }

    [Fact]
    public void Guard_AssignsIdNameAndResources()
    {
        Guid id = Guid.NewGuid();

        Guard guard = new Guard(id, "Tom");

        Assert.Equal(id, guard.Id);
        Assert.Equal("Tom", guard.Name);
        Assert.Equal(120, guard.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(80, guard.GetResourceMaxValue(CharacterResource.Sp));
        Assert.IsType<GuardConversation>(guard.Conversation);
    }

    [Fact]
    public void Guard_NobodyToAttack_Roams()
    {
        World world = new TestWorldBuilder().WithInhabitant(_guard, Center)
                                            .WithInhabitant(_hero, NextToCenter)
                                            .WithInhabitant(new Wolf(Guid.NewGuid()), new Point(6, 7))
                                            .Build();

        Assert.IsType<WalkAction>(_guard.GetAction(world));
    }

    [Fact]
    public void Guard_CriminalInSight_AttacksItEvenIfItIsAlsoACitizen()
    {
        Bandit bandit = new Bandit(Guid.NewGuid(), "Bandit");
        bandit.AddFaction(CharacterFaction.Citizen);
        World world = new TestWorldBuilder().WithSize(30, 1).WithInhabitant(_guard, new Point(10, 0)).WithInhabitant(bandit, new Point(16, 0)).Build();

        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(_guard.GetAction(world)).Direction);

        world.CurrentMap.MoveInhabitant(bandit, new Point(11, 0));
        AssertAttacks(_guard, bandit, world);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1000)]
    public void PlayerAttacksOrKillsACitizen_EveryGuardBecomesHostileEvenWithoutSeeingIt(int damage)
    {
        Guard farGuard = new Guard(Guid.NewGuid(), "Far");
        Citizen citizen = TestCharacters.CreateCitizen();
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = new TestWorldBuilder().WithSize(40, 15)
                                            .WithInhabitant(_guard, Center)
                                            .WithInhabitant(farGuard, new Point(39, 14))
                                            .WithInhabitant(_hero, NextToCenter)
                                            .WithInhabitant(citizen, new Point(9, 7))
                                            .WithInhabitant(blacksmith, new Point(8, 8))
                                            .Build();
        Assert.False(_guard.IsHostileTo(_hero, world));

        Attack(_hero, citizen, world, damage);

        Assert.True(_guard.IsHostileTo(_hero, world));
        Assert.True(farGuard.IsHostileTo(_hero, world));
        AssertAttacks(_guard, _hero, world);
        Assert.IsType<PassAction>(blacksmith.GetAction(world));
        Assert.Single(_eventBag.Events.OfType<FactionBecameHostileEvent>());
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void OnlyFailedTheftFromTheCitizenFactionAlertsTheGuards(bool citizenFaction, bool shouldFail)
    {
        Citizen victim = TestCharacters.CreateCitizen();
        if (!citizenFaction)
            victim.RemoveFaction(CharacterFaction.Citizen);
        Item apple = new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        victim.AddItem(apple);

        if (shouldFail)
            victim.AlterStat(CharacterStat.StealthDetection, 100, _eventBag);
        else
            _hero.AlterStat(CharacterStat.Stealing, 100, _eventBag);

        World world = new TestWorldBuilder().WithInhabitant(_hero, Center)
                                            .WithInhabitant(victim, NextToCenter)
                                            .WithInhabitant(_guard, new Point(0, 0))
                                            .Build();
        StealItemsAction action = new StealItemsAction(new List<Item> { apple }, victim);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));
        action.Perform(_hero, world, _eventBag);

        Assert.Equal(shouldFail, victim.HasItem(apple));
        Assert.Equal(citizenFaction && shouldFail, _guard.IsHostileTo(_hero, world));
        Assert.Equal(citizenFaction && shouldFail, _eventBag.Events.Any(evt => evt is FactionBecameHostileEvent));
    }

    [Fact]
    public void PlayerAttacksAGuard_EveryGuardOfEveryMapStaysHostileAfterLeaving()
    {
        Guard otherGuard = new Guard(Guid.NewGuid(), "Other");
        Guard castleGuard = new Guard(Guid.NewGuid(), "Castle");
        World world = new TestWorldBuilder().WithInhabitant(_guard, Center).WithInhabitant(_hero, NextToCenter).WithInhabitant(otherGuard, new Point(0, 0)).Build();
        TileMap city = world.CurrentMap;
        TileMap castle = new TileMap(new Tile[15, 15]);
        castle.AddInhabitant(castleGuard, Center);

        Attack(_hero, _guard, world);
        world.ChangeMap(castle, NextToCenter, world.Players[0]);

        AssertAttacks(castleGuard, _hero, world);

        world.ChangeMap(city, NextToCenter, world.Players[0]);

        AssertAttacks(_guard, _hero, world);
        Assert.True(otherGuard.IsHostileTo(_hero, world));
    }

    [Fact]
    public void WolfAttacksAGuard_OnlyThatGuardFightsItAndNobodyTurnsAgainstThePlayer()
    {
        Wolf wolf = new Wolf(Guid.NewGuid());
        Guard otherGuard = new Guard(Guid.NewGuid(), "Other");
        World world = new TestWorldBuilder().WithInhabitant(_guard, Center)
                                            .WithInhabitant(wolf, NextToCenter)
                                            .WithInhabitant(otherGuard, new Point(9, 7))
                                            .WithInhabitant(_hero, new Point(7, 8))
                                            .Build();

        Attack(wolf, _guard, world);

        AssertAttacks(_guard, wolf, world);
        Assert.False(otherGuard.IsHostileTo(wolf, world));
        Assert.IsType<WalkAction>(otherGuard.GetAction(world));
        Assert.False(_guard.IsHostileTo(_hero, world));
    }

    [Fact]
    public void PlayerAttacksItself_NoGuardBecomesHostile()
    {
        World world = new TestWorldBuilder().WithInhabitant(_guard, Center).WithInhabitant(_hero, NextToCenter).Build();

        Attack(_hero, _hero, world);

        Assert.False(_guard.IsHostileTo(_hero, world));
        Assert.IsType<WalkAction>(_guard.GetAction(world));
    }

    [Fact]
    public void Blacksmith_Attacked_HitsBackWithoutLeavingItsPlace()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = new TestWorldBuilder().WithInhabitant(blacksmith, Center).WithInhabitant(_hero, NextToCenter).Build();
        Attack(_hero, blacksmith, world);
        AssertAttacks(blacksmith, _hero, world);

        world.CurrentMap.MoveInhabitant(_hero, new Point(9, 7));
        Assert.IsType<PassAction>(blacksmith.GetAction(world));

        world.CurrentMap.MoveInhabitant(_hero, NextToCenter);
        AssertAttacks(blacksmith, _hero, world);
    }

    [Fact]
    public void Blacksmith_ThePlayerLeavesAndComesBack_IsPeacefulAgain()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = new TestWorldBuilder().WithInhabitant(blacksmith, Center).WithInhabitant(_hero, NextToCenter).Build();
        TileMap city = world.CurrentMap;
        Attack(_hero, blacksmith, world);

        world.ChangeMap(new TileMap(new Tile[5, 5]), new Point(1, 1), world.Players[0]);
        world.ChangeMap(city, NextToCenter, world.Players[0]);

        Assert.False(blacksmith.IsHostileTo(_hero, world));
        Assert.IsType<PassAction>(blacksmith.GetAction(world));
    }

    [Fact]
    public void Citizen_Attacked_RunsAwayFromItsAttackerOnly()
    {
        Citizen citizen = TestCharacters.CreateCitizen();
        World world = new TestWorldBuilder().WithSize(30, 1)
                                            .WithInhabitant(citizen, new Point(15, 0))
                                            .WithInhabitant(_hero, new Point(14, 0))
                                            .WithInhabitant(_guard, new Point(29, 0))
                                            .Build();
        Assert.IsType<PassAction>(citizen.GetAction(world));

        Attack(_hero, citizen, world);

        Assert.Equal(new Point(1, 0), Assert.IsType<WalkAction>(citizen.GetAction(world)).Direction);
    }

    [Fact]
    public void GuardAndBandit_PlayingTheirTurns_FightUntilOneOfThemDies()
    {
        World blueprintsWorld = new TestWorldBuilder().WithAllDemoItemTypes().WithAllDemoEnchantments().Build();
        Humanoid guard = new GuardBlueprint().Create(Guid.NewGuid(), "Guard", blueprintsWorld);
        Humanoid bandit = new BanditBlueprint().Create(Guid.NewGuid(), "Bandit", blueprintsWorld);
        World world = new TestWorldBuilder().WithSize(20, 3)
                                            .WithHero(_hero)
                                            .WithInhabitant(guard, new Point(1, 1))
                                            .WithInhabitant(bandit, new Point(6, 1))
                                            .Build();

        GameEngine engine = new GameEngine(world);
        //Without players, each call plays one round.
        for (int round = 0; round < 100 && world.CurrentMap.Inhabitants.Count > 1; round++)
        {
            engine.Next(_eventBag);
        }

        Assert.Single(world.CurrentMap.Inhabitants);
        Assert.Contains(_eventBag.Events.OfType<MeleeAttackEvent>(), x => x.Attacker == guard && x.Target == bandit);
        Assert.Contains(_eventBag.Events.OfType<MeleeAttackEvent>(), x => x.Attacker == bandit && x.Target == guard);
    }
}
