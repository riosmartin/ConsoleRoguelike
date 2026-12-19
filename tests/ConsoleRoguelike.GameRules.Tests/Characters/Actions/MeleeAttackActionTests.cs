namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class MeleeAttackActionTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _attacker = new TestHumanoid("Attacker");
    private readonly TestCreature _defender = new TestCreature("Defender", maxHp: 100);

    private World CreateWorld(Point defenderPosition)
    {
        return new TestWorldBuilder().WithInhabitant(_attacker, new Point(2, 2)).WithInhabitant(_defender, defenderPosition).Build();
    }

    [Fact]
    public void Costs_ConsumesTheTurnWithoutOtherCosts()
    {
        _attacker.EquipItem(new TestMeleeWeapon(), BodyPart.MainHand, _eventBag);
        MeleeAttackAction action = new MeleeAttackAction(new Point(2, 3));

        Assert.True(action.ConsumesTurn);
        Assert.Empty(action.GetActionCosts(_attacker));
    }

    [Fact]
    public void Validate_AdjacentAttackableTarget_Succeeds()
    {
        World world = CreateWorld(new Point(2, 3));

        Assert.IsType<SuccessfulActionResult>(new MeleeAttackAction(new Point(2, 3)).Validate(_attacker, world));
    }

    [Theory]
    [InlineData(3, 3)]
    [InlineData(2, 4)]
    public void Validate_NonAdjacentTarget_ReturnsOutOfRange(int x, int y)
    {
        World world = CreateWorld(new Point(x, y));

        Assert.IsType<OutOfRangeResult>(new MeleeAttackAction(new Point(x, y)).Validate(_attacker, world));
    }

    [Fact]
    public void Validate_EmptyTile_ReturnsInvalidTarget()
    {
        World world = CreateWorld(new Point(5, 5));

        Assert.IsType<InvalidTargetResult>(new MeleeAttackAction(new Point(2, 3)).Validate(_attacker, world));
    }

    [Fact]
    public void Perform_AttacksWithEveryWeaponAndReportsEachAttackBeforeItsConsequences()
    {
        _attacker.EquipItem(new TestMeleeWeapon(damage: 10), BodyPart.MainHand, _eventBag);
        _attacker.EquipItem(new TestMeleeWeapon(damage: 5), BodyPart.OffHand, _eventBag);
        World world = CreateWorld(new Point(2, 3));
        EventBag eventBag = new EventBag();

        new MeleeAttackAction(new Point(2, 3)).Perform(_attacker, world, eventBag);

        Assert.Equal(85, _defender.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Collection(eventBag.Events,
                          x => Assert.Equal(10, Assert.IsType<MeleeAttackEvent>(x).AttackResult.DamageDealt),
                          x => Assert.IsType<CharacterResourceCurrentValueChangedEvent>(x),
                          x => Assert.IsType<CharacterBecameHostileEvent>(x),
                          x => Assert.Equal(5, Assert.IsType<MeleeAttackEvent>(x).AttackResult.DamageDealt),
                          x => Assert.IsType<CharacterResourceCurrentValueChangedEvent>(x));
    }

    [Fact]
    public void Perform_OnHit_AppliesTheWeaponOnHitEffects()
    {
        TestMeleeWeapon weapon = new TestMeleeWeapon(damage: 10);
        TestOnHitEffect onHitEffect = new TestOnHitEffect();
        weapon.AddOnHitEffect(onHitEffect);
        _attacker.EquipItem(weapon, BodyPart.MainHand, _eventBag);
        World world = CreateWorld(new Point(2, 3));

        new MeleeAttackAction(new Point(2, 3)).Perform(_attacker, world, _eventBag);

        Assert.Equal(new[] { ((Character)_attacker, (TileInhabitant)_defender) }, onHitEffect.Applications);
    }

    [Fact]
    public void Perform_TargetAlreadyDead_DoesNotApplyOnHitEffects()
    {
        TestMeleeWeapon weapon = new TestMeleeWeapon(damage: 10);
        TestOnHitEffect onHitEffect = new TestOnHitEffect();
        weapon.AddOnHitEffect(onHitEffect);
        _attacker.EquipItem(weapon, BodyPart.MainHand, _eventBag);
        World world = CreateWorld(new Point(2, 3));
        _defender.AlterResourceCurrentValue(CharacterResource.Hp, -100, _eventBag);
        EventBag eventBag = new EventBag();

        new MeleeAttackAction(new Point(2, 3)).Perform(_attacker, world, eventBag);

        Assert.Empty(onHitEffect.Applications);
        Assert.Equal(AttackResultType.Ignored, Assert.IsType<MeleeAttackEvent>(Assert.Single(eventBag.Events)).AttackResult.Type);
    }

    [Fact]
    public void Perform_LethalAttack_KillsTheTarget()
    {
        _attacker.EquipItem(new TestMeleeWeapon(damage: 500), BodyPart.MainHand, _eventBag);
        World world = CreateWorld(new Point(2, 3));
        EventBag eventBag = new EventBag();

        new MeleeAttackAction(new Point(2, 3)).Perform(_attacker, world, eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(_defender));
        Assert.IsType<MeleeAttackEvent>(eventBag.Events.First());
        Assert.IsType<CharacterDiedEvent>(eventBag.Events.Last());
    }

    [Theory]
    [InlineData(100, 0, 32)]
    [InlineData(100, 100, 8)]
    [InlineData(10, 0, 16)]
    public void Perform_PlayerWithTwoWeapons_TrainsEachResolvedStrike(int hp, int dodge, int xp)
    {
        TestPlayer player = new TestPlayer();
        TestCreature target = new TestCreature(maxHp: hp);
        World world = new TestWorldBuilder().WithHero(player, new Point(2, 2)).WithInhabitant(target, new Point(2, 3)).Build();
        player.EquipItem(new TestMeleeWeapon(10), BodyPart.MainHand, _eventBag);
        player.EquipItem(new TestMeleeWeapon(10), BodyPart.OffHand, _eventBag);
        target.AlterStat(CharacterStat.Dodge, dodge, _eventBag);

        new MeleeAttackAction(new Point(2, 3), target).Perform(player, world, _eventBag);

        Assert.Equal(xp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Swords)));
        Assert.Equal(xp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.DualWielding)));
    }

    [Fact]
    public void Perform_PlayerWithoutWeapon_DoesNotTrainAWeaponSkill()
    {
        TestPlayer player = new TestPlayer();
        World world = new TestWorldBuilder().WithHero(player, new Point(2, 2)).WithInhabitant(_defender, new Point(2, 3)).Build();

        new MeleeAttackAction(new Point(2, 3), _defender).Perform(player, world, _eventBag);

        Assert.All(Enum.GetValues<CharacterSkill>(), skill => Assert.Equal(0, player.GetBaseSkill(skill)));
        Assert.Equal(0, player.GetBaseSkill(CharacterSkill.DualWielding));
    }
}
