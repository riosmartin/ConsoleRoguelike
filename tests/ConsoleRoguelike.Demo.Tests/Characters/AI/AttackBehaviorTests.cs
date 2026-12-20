namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

/// <summary>
/// The performer attacks the citizens that come within 5 tiles.
/// </summary>
public class AttackBehaviorTests
{
    private static readonly CharacterDetector Detector = new CharacterDetector(new DetectionRule(x => x.HasFaction(CharacterFaction.Citizen), 5));

    private readonly TestCreature _performer = new TestCreature();
    private readonly Citizen _target = TestCharacters.CreateCitizen("Target");
    private readonly Citizen _other = TestCharacters.CreateCitizen("Other");
    private readonly AttackBehavior _behavior = new AttackBehavior(Detector);

    private CharacterAction GetAction(World world)
    {
        return _behavior.GetAction(_performer, world);
    }

    private void AssertWalks(Point expectedDirection, World world)
    {
        Assert.Equal(expectedDirection, Assert.IsType<WalkAction>(GetAction(world)).Direction);
    }

    private void AssertAttacks(Character expectedTarget, World world)
    {
        Assert.Equal(world.CurrentMap.GetInhabitantPosition(expectedTarget), Assert.IsType<MeleeAttackAction>(GetAction(world)).Target);
    }

    private void Attack(Character attacker, World world)
    {
        _performer.ReceiveAttack(new Attack(attacker, AttackType.Melee, DamageType.True, 1, 100, 0, null), world, new EventBag());
    }

    private World CreateCorridor(int length, Point performerPosition, Point targetPosition)
    {
        return new TestWorldBuilder().WithSize(length, 1).WithInhabitant(_performer, performerPosition).WithInhabitant(_target, targetPosition).Build();
    }

    [Fact]
    public void GetAction_StationaryArcherFiresAndStopsWhenAmmoRunsOut()
    {
        Citizen archer = TestCharacters.CreateCitizen("Archer");
        EventBag events = new EventBag();
        LongBow bow = new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        archer.EquipItem(bow, BodyPart.MainHand, events);
        archer.AddItem(new ConsoleRoguelike.Demo.Items.Instances.Ammunition.Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        World world = new TestWorldBuilder().WithInhabitant(archer, new Point(2, 2)).WithInhabitant(_target, new Point(5, 2)).Build();
        AttackBehavior behavior = new AttackBehavior(Detector, canMove: false);
        RangedAttackAction shot = Assert.IsType<RangedAttackAction>(behavior.GetAction(archer, world));
        shot.Perform(archer, world, events);
        Assert.DoesNotContain(archer.GetItems(), x => x.Category == ItemCategory.Ammunition);
        Assert.Null(behavior.GetAction(archer, world));
    }

    [Fact]
    public void GetAction_StationaryArcherDoesNotFireThroughAnInterveningCreature()
    {
        Citizen archer = TestCharacters.CreateCitizen("Archer");
        TestCreature blocker = new TestCreature();
        EventBag events = new EventBag();
        LongBow bow = new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        archer.EquipItem(bow, BodyPart.MainHand, events);
        archer.AddItem(new ConsoleRoguelike.Demo.Items.Instances.Ammunition.Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        World world = new TestWorldBuilder().WithInhabitant(archer, new Point(2, 2))
            .WithInhabitant(blocker, new Point(3, 2)).WithInhabitant(_target, new Point(5, 2)).Build();
        AttackBehavior behavior = new AttackBehavior(Detector, canMove: false);
        Assert.Null(behavior.GetAction(archer, world));
        Assert.Single(archer.GetItems(), x => x.Category == ItemCategory.Ammunition);
    }

    [Fact]
    public void GetAction_NobodyToAttack_ReturnsNull()
    {
        Assert.Null(GetAction(CreateCorridor(10, new Point(0, 0), new Point(6, 0))));
    }

    [Fact]
    public void GetAction_TargetNearby_WalksTowardsItAndAttacksWhenAdjacent()
    {
        World world = CreateCorridor(10, new Point(0, 0), new Point(5, 0));
        AssertWalks(new Point(1, 0), world);

        world.CurrentMap.MoveInhabitant(_performer, new Point(4, 0));

        AssertAttacks(_target, world);
    }

    [Fact]
    public void GetAction_TargetGoesBeyondTheNoticeDistance_KeepsFollowingItWhileInSight()
    {
        World world = CreateCorridor(10, new Point(0, 0), new Point(5, 0));
        GetAction(world);

        world.CurrentMap.MoveInhabitant(_target, new Point(6, 0));

        AssertWalks(new Point(1, 0), world);
    }

    [Fact]
    public void GetAction_AnotherTargetComesCloser_KeepsTheFirstOne()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5))
                                            .WithInhabitant(_target, new Point(9, 5))
                                            .WithInhabitant(_other, new Point(14, 14))
                                            .Build();
        AssertWalks(new Point(1, 0), world);

        world.CurrentMap.MoveInhabitant(_other, new Point(4, 5));

        AssertWalks(new Point(1, 0), world);
    }

    [Fact]
    public void GetAction_AttackedBySomeoneElse_SwitchesToTheLatestAttackerAndKeepsIt()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5))
                                            .WithInhabitant(_target, new Point(6, 5))
                                            .WithInhabitant(_other, new Point(5, 6))
                                            .Build();
        AssertAttacks(_target, world);

        Attack(_target, world);
        Attack(_other, world);

        AssertAttacks(_other, world);
        AssertAttacks(_other, world);

        Attack(_target, world);

        AssertAttacks(_target, world);
    }

    [Fact]
    public void GetAction_AttackedBySomeoneItWouldNotAttack_DefendsItself()
    {
        TestCreature stranger = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5)).WithInhabitant(stranger, new Point(5, 6)).Build();
        Assert.Null(GetAction(world));

        Attack(stranger, world);

        AssertAttacks(stranger, world);
    }

    [Fact]
    public void GetAction_TargetOutOfSight_GoesToWhereItWasLastSeenAndThenGivesUp()
    {
        World world = new TestWorldBuilder().WithSize(9, 9).WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(_target, new Point(3, 0)).Build();
        for (int x = 0; x < world.CurrentMap.Width; x++)
        {
            world.CurrentMap.SetTile(x, 1, Tile.StoneWall);
        }
        AssertWalks(new Point(1, 0), world);
        world.CurrentMap.MoveInhabitant(_target, new Point(3, 5));

        for (int x = 1; x <= 3; x++)
        {
            AssertWalks(new Point(1, 0), world);
            world.CurrentMap.MoveInhabitant(_performer, new Point(x, 0));
        }

        Assert.Null(GetAction(world));
    }

    [Fact]
    public void GetAction_TargetSeenAgainWhileLookingForIt_KeepsFollowingIt()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(_target, new Point(3, 0)).Build();
        GetAction(world);
        world.CurrentMap.MoveInhabitant(_target, new Point(0, 12));
        AssertWalks(new Point(1, 0), world);

        world.CurrentMap.MoveInhabitant(_target, new Point(0, 6));

        AssertWalks(new Point(0, 1), world);
    }

    [Fact]
    public void GetAction_TargetDies_ChoosesAnotherOne()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5))
                                            .WithInhabitant(_target, new Point(6, 5))
                                            .WithInhabitant(_other, new Point(5, 7))
                                            .Build();
        AssertAttacks(_target, world);

        world.RemoveCharacter(_target);

        AssertWalks(new Point(0, 1), world);
    }

    [Fact]
    public void GetAction_NoLongerHostileToItsTarget_LeavesIt()
    {
        TestCreature stranger = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5)).WithInhabitant(stranger, new Point(5, 6)).Build();
        Attack(stranger, world);
        AssertAttacks(stranger, world);

        _performer.OnPlayerLeftMap();

        Assert.Null(GetAction(world));
    }

    [Fact]
    public void GetAction_NearestTargetOutOfReach_ChoosesTheNextOne()
    {
        //The water can't be walked on, but it doesn't block the view.
        World world = new TestWorldBuilder().WithSize(8, 1)
                                            .WithInhabitant(_performer, new Point(3, 0))
                                            .WithInhabitant(_target, new Point(1, 0))
                                            .WithInhabitant(_other, new Point(7, 0))
                                            .WithTile(new Point(2, 0), Tile.Water)
                                            .Build();

        AssertWalks(new Point(1, 0), world);
    }

    [Fact]
    public void GetAction_WayBlocked_WaitsAndAfterThreeActionsChoosesAgain()
    {
        TestCreature blocker = new TestCreature();
        World world = new TestWorldBuilder().WithSize(11, 1)
                                            .WithInhabitant(_performer, new Point(5, 0))
                                            .WithInhabitant(_target, new Point(8, 0))
                                            .WithInhabitant(blocker, new Point(10, 0))
                                            .WithInhabitant(_other, new Point(0, 0))
                                            .Build();
        AssertWalks(new Point(1, 0), world);
        world.CurrentMap.MoveInhabitant(blocker, new Point(6, 0));

        Assert.IsType<PassAction>(GetAction(world));
        Assert.IsType<PassAction>(GetAction(world));
        AssertWalks(new Point(-1, 0), world);
    }

    [Fact]
    public void GetAction_SomeoneElseIsWhereTheTargetWasLastSeen_WaitsAndThenGivesUp()
    {
        TestCreature stranger = new TestCreature();
        World world = new TestWorldBuilder().WithSize(20, 1)
                                            .WithInhabitant(_performer, new Point(0, 0))
                                            .WithInhabitant(_target, new Point(2, 0))
                                            .WithInhabitant(stranger, new Point(19, 0))
                                            .Build();
        GetAction(world);
        world.CurrentMap.MoveInhabitant(_target, new Point(15, 0));
        world.CurrentMap.MoveInhabitant(_performer, new Point(1, 0));
        world.CurrentMap.MoveInhabitant(stranger, new Point(2, 0));

        Assert.IsType<PassAction>(GetAction(world));
        Assert.IsType<PassAction>(GetAction(world));
        Assert.Null(GetAction(world));
    }

    [Fact]
    public void OnPlayerLeftMap_TargetIsThePlayer_ForgetsIt()
    {
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(hero, new Point(3, 0)).Build();
        GetAction(world);
        world.CurrentMap.MoveInhabitant(hero, new Point(14, 14));

        _behavior.OnPlayerLeftMap();

        Assert.Null(GetAction(world));
    }

    [Fact]
    public void OnPlayerLeftMap_TargetIsNotThePlayer_KeepsIt()
    {
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(0, 0)).WithInhabitant(_target, new Point(3, 0)).Build();
        GetAction(world);
        world.CurrentMap.MoveInhabitant(_target, new Point(14, 14));

        _behavior.OnPlayerLeftMap();

        AssertWalks(new Point(1, 0), world);
    }

    [Fact]
    public void GetAction_CannotMove_OnlyAttacksWhoeverIsAdjacent()
    {
        AttackBehavior behavior = new AttackBehavior(Detector, false);
        World world = new TestWorldBuilder().WithInhabitant(_performer, new Point(5, 5))
                                            .WithInhabitant(_target, new Point(5, 7))
                                            .WithInhabitant(_other, new Point(8, 5))
                                            .Build();
        Assert.Null(behavior.GetAction(_performer, world));

        world.CurrentMap.MoveInhabitant(_target, new Point(5, 6));
        Assert.Equal(new Point(5, 6), Assert.IsType<MeleeAttackAction>(behavior.GetAction(_performer, world)).Target);

        //Attacked from afar, it still hits the one it can reach.
        Attack(_other, world);
        Assert.Equal(new Point(5, 6), Assert.IsType<MeleeAttackAction>(behavior.GetAction(_performer, world)).Target);
    }
}
