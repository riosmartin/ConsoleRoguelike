using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class RangedAttackActionTests
{
    private readonly EventBag _events = new EventBag();
    private readonly TestPlayer _shooter = new TestPlayer();
    private readonly TestCreature _target = new TestCreature(maxHp: 100);
    private readonly TestRangedWeapon _weapon = new TestRangedWeapon(20);

    private World CreateWorld(Point position, int ammo = 1, bool wall = false)
    {
        _shooter.EquipItem(_weapon, BodyPart.MainHand, _events);
        for (int i = 0; i < ammo; i++)
            _shooter.AddItem(new TestAmmo());
        TestWorldBuilder builder = new TestWorldBuilder().WithHero(_shooter, new Point(2, 2)).WithInhabitant(_target, position);
        if (wall)
            builder.WithTile(new Point(3, 2), Tile.StoneWall);
        return builder.Build();
    }

    [Fact]
    public void Shot_ConsumesExactlyOneMatchingAmmoAndReportsTheAttackFirst()
    {
        Point position = new Point(5, 2);
        World world = CreateWorld(position, ammo: 2);
        Item other = TestItems.Create(category: ItemCategory.Ammunition);
        _shooter.AddItem(other);
        RangedAttackAction action = new RangedAttackAction(position, _target);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_shooter, world));
        Assert.Equal(2, _shooter.GetItems().OfType<TestAmmo>().Count());

        EventBag events = new EventBag();
        action.Perform(_shooter, world, events);

        Assert.Single(_shooter.GetItems().OfType<TestAmmo>());
        Assert.Contains(other, _shooter.GetItems());
        Assert.Equal(80, _target.GetResourceCurrentValue(CharacterResource.Hp));
        RangedProjectileEvent flight = Assert.IsType<RangedProjectileEvent>(events.Events[0]);
        Assert.Equal(new[] { new Point(3, 2), new Point(4, 2), position }, flight.Path);
        Assert.True(flight.ReachesTarget);
        Assert.Equal(20, Assert.IsType<RangedAttackEvent>(events.Events[1]).AttackResult.DamageDealt);
    }

    [Fact]
    public void Shot_InterceptsAnInhabitantBeforeItsTarget()
    {
        Point position = new Point(5, 2);
        World world = CreateWorld(position);
        TestCreature blocker = new TestCreature(maxHp: 100);
        world.CurrentMap.AddInhabitant(blocker, new Point(3, 2));
        RangedAttackAction action = new RangedAttackAction(position, _target);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_shooter, world));

        EventBag events = new EventBag();
        action.Perform(_shooter, world, events);

        RangedProjectileEvent flight = Assert.IsType<RangedProjectileEvent>(events.Events[0]);
        Assert.Equal(new[] { new Point(3, 2) }, flight.Path);
        Assert.Same(blocker, Assert.IsType<RangedAttackEvent>(events.Events[1]).Target);
        Assert.Equal(80, blocker.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(100, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Empty(_shooter.GetItems().OfType<TestAmmo>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Shot_AtAnEmptyTileOrWallSpendsAmmoAndShowsItsFlight(bool wall)
    {
        World world = CreateWorld(new Point(5, 2), wall: wall);
        Point aim = new Point(3, 2);
        RangedAttackAction action = new RangedAttackAction(aim);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_shooter, world));

        EventBag events = new EventBag();
        action.Perform(_shooter, world, events);

        RangedProjectileEvent flight = Assert.Single(events.Events.OfType<RangedProjectileEvent>());
        Assert.Equal(new[] { aim }, flight.Path);
        Assert.False(flight.ReachesTarget);
        Assert.Equal(wall, flight.HitsObstacle);
        Assert.Empty(events.Events.OfType<RangedAttackEvent>());
        Assert.Empty(_shooter.GetItems().OfType<TestAmmo>());
    }

    [Fact]
    public void Shot_WithASecondWeapon_AlsoTrainsDualWeapons()
    {
        Point position = new Point(5, 2);
        World world = CreateWorld(position);
        _shooter.EquipItem(new TestMeleeWeapon(), BodyPart.OffHand, _events);

        new RangedAttackAction(position, _target).Perform(_shooter, world, _events);

        Assert.Equal(16, SkillExperience.CurrentXp(_shooter.GetBaseSkill(CharacterSkill.Bows)));
        Assert.Equal(16, SkillExperience.CurrentXp(_shooter.GetBaseSkill(CharacterSkill.DualWielding)));
    }

    [Theory]
    [InlineData(0, 0, 0, AttackResultType.Missed, 0)]
    [InlineData(100, 100, 0, AttackResultType.Dodged, 0)]
    [InlineData(100, 0, 100, AttackResultType.Hit, 30)]
    public void Shot_ConsumesLastAmmoForEveryOutcome(int hit, int dodge, int crit, AttackResultType type, int damage)
    {
        Point position = new Point(5, 2);
        World world = CreateWorld(position);
        _weapon.HitChance = hit;
        _weapon.CritChance = crit;
        _target.AlterStat(CharacterStat.Dodge, dodge, _events);
        TestOnHitEffect effect = new TestOnHitEffect();
        _weapon.AddOnHitEffect(effect, _events);
        RangedAttackAction action = new RangedAttackAction(position, _target);
        EventBag events = new EventBag();
        action.Perform(_shooter, world, events);

        Assert.IsType<RangedProjectileEvent>(events.Events[0]);
        AttackResult result = Assert.IsType<RangedAttackEvent>(events.Events[1]).AttackResult;
        Assert.Equal(type, result.Type);
        Assert.Equal(damage, result.DamageDealt);
        Assert.Equal(type == AttackResultType.Hit, result.IsCritical);
        Assert.Equal(type == AttackResultType.Hit ? 1 : 0, effect.Applications.Count);
        Assert.Empty(_shooter.GetItems().OfType<TestAmmo>());
        Assert.IsType<NotEnoughAmmoResult>(action.Validate(_shooter, world));
        Assert.True(_target.IsHostileTo(_shooter, world));
        Assert.Equal(type == AttackResultType.Hit ? 16 : 4, SkillExperience.CurrentXp(_shooter.GetBaseSkill(CharacterSkill.Bows)));
    }

    [Theory]
    [InlineData(5, 6, true)]
    [InlineData(6, 6, false)]
    public void Validate_UsesStraightLineRange(int x, int y, bool inRange)
    {
        Point position = new Point(x, y);
        World world = CreateWorld(position);
        ActionResult result = new RangedAttackAction(position, _target).Validate(_shooter, world);
        Assert.Equal(inRange ? typeof(SuccessfulActionResult) : typeof(OutOfRangeResult), result.GetType());
    }

    [Fact]
    public void Validate_BlockedSightAndMoveRejectTheShot()
    {
        Point position = new Point(4, 2);
        World world = CreateWorld(position, wall: true);
        RangedAttackAction action = new RangedAttackAction(position, _target);
        Assert.IsType<OutOfLineOfSightResult>(action.Validate(_shooter, world));
        world.CurrentMap.MoveInhabitant(_target, new Point(4, 3));
        Assert.IsType<InvalidTargetResult>(action.Validate(_shooter, world));
        Assert.Single(_shooter.GetItems().OfType<TestAmmo>());
    }

    [Fact]
    public void Validate_WeaponRemovedWhileTargetingRejectsTheShot()
    {
        Point position = new Point(5, 2);
        World world = CreateWorld(position);
        _shooter.UnequipItem(BodyPart.MainHand, _events);
        RangedAttackAction action = new RangedAttackAction(position, _target);
        Assert.IsType<NoRangedWeaponResult>(action.Validate(_shooter, world));
        Assert.Single(_shooter.GetItems().OfType<TestAmmo>());
    }

    [Fact]
    public void InvalidAmmo_DoesNotEndTheTurn_ValidShotDoes()
    {
        Point position = new Point(4, 2);
        World world = CreateWorld(position, ammo: 0);
        _shooter.AddItem(TestItems.Create(category: ItemCategory.Ammunition));
        TurnProcessor processor = new TurnProcessor(new NullLogger());
        ActionResult rejected = null;
        processor.OnInvalidActionResult += (_, _, result) => rejected = result;
        processor.StartTurn(_shooter, world, _events);
        RangedAttackAction action = new RangedAttackAction(position, _target);
        processor.ExecuteAction(_shooter, action, world, _events);
        Assert.IsType<NotEnoughAmmoResult>(rejected);
        Assert.Equal(TurnState.PlayingTurn, _shooter.TurnState);
        Assert.Equal(100, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(0, _shooter.GetBaseSkill(CharacterSkill.Bows));
        _shooter.AddItem(new TestAmmo());
        processor.ExecuteAction(_shooter, action, world, _events);
        Assert.Equal(TurnState.EndingTurn, _shooter.TurnState);
        Assert.Empty(_shooter.GetItems().OfType<TestAmmo>());
    }
}
