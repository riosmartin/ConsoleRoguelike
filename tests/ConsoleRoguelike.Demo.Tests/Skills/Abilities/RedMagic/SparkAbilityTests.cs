namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities.RedMagic;

public class SparkAbilityTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly SparkAbility _ability = new SparkAbility();
    private readonly Hero _caster = TestCharacters.CreateHero();
    private readonly Citizen _target = TestCharacters.CreateCitizen();

    private World CreateWorld(Point targetPosition)
    {
        return new TestWorldBuilder().WithInhabitant(_caster, new Point(1, 1))
                                     .WithInhabitant(_target, targetPosition)
                                     .Build();
    }

    [Fact]
    public void Ability_IsARangedRedMagicTileAbility()
    {
        Assert.Equal(CharacterSkill.RedMagic, _ability.ParentSkill);
        Assert.Equal(1, _ability.MinimumSkillRequired);
        Assert.Equal(3, _ability.Range);
        Assert.Equal(0, _ability.Cooldown);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 } }, _ability.AbilityCosts);
        Assert.True(_ability.ConsumesTurn);
    }

    [Theory]
    [InlineData(0, 0, 20)]
    [InlineData(20, 0, 40)]
    [InlineData(0, 50, 40)]
    [InlineData(20, 50, 60)]
    public void GetScaledDamage_ScalesWithIntelligenceAndRedMagic(int intelligence, int redMagic, int expected)
    {
        if (intelligence != 0)
            _caster.AlterAttribute(CharacterAttribute.Intelligence, intelligence, _eventBag);
        if (redMagic != 0)
            _caster.AlterBonusSkill(CharacterSkill.RedMagic, redMagic, _eventBag);

        Assert.Equal(expected, _ability.GetScaledDamage(_caster));
    }

    [Fact]
    public void ValidateCasting_CharacterWithinRange_Succeeds()
    {
        World world = CreateWorld(new Point(4, 1));

        Assert.IsType<SuccessfulActionResult>(_ability.ValidateCasting(_caster, new Point(4, 1), world));
    }

    [Fact]
    public void ValidateCasting_TileFartherThanTheRange_ReturnsOutOfRange()
    {
        World world = CreateWorld(new Point(4, 2));

        Assert.IsType<OutOfRangeResult>(_ability.ValidateCasting(_caster, new Point(4, 2), world));
    }

    [Fact]
    public void ValidateCasting_EmptyTile_ReturnsInvalidTarget()
    {
        World world = CreateWorld(new Point(4, 1));

        Assert.IsType<InvalidTargetResult>(_ability.ValidateCasting(_caster, new Point(2, 2), world));
    }

    [Fact]
    public void ValidateCasting_NonCharacterInhabitant_ReturnsInvalidTarget()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        World world = new TestWorldBuilder().WithInhabitant(_caster, new Point(1, 1))
                                            .WithInhabitant(signpost, new Point(2, 1))
                                            .Build();

        Assert.IsType<InvalidTargetResult>(_ability.ValidateCasting(_caster, new Point(2, 1), world));
    }

    [Fact]
    public void Cast_DealsMagicalDamageToTheTargetAndEmitsAnEventBeforeItsConsequences()
    {
        World world = CreateWorld(new Point(3, 1));

        _ability.Cast(_caster, new Point(3, 1), world, _eventBag);

        Assert.Equal(80, _target.GetResourceCurrentValue(CharacterResource.Hp));
        SparkAbilityEvent sparkEvent = Assert.IsType<SparkAbilityEvent>(_eventBag.Events.First());
        Assert.Equal(new SparkAbilityEvent(_caster, _target, new AttackResult(20)), sparkEvent);
        Assert.Equal(16, Assert.Single(_eventBag.Events.OfType<CharacterSkillXpChangedEvent>()).Delta);
    }

    [Fact]
    public void Cast_IsReducedByMagicalResistance()
    {
        World world = CreateWorld(new Point(3, 1));
        _target.AlterStat(CharacterStat.MagicalResistance, 100, _eventBag);

        _ability.Cast(_caster, new Point(3, 1), world, _eventBag);

        Assert.Equal(90, _target.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void Cast_LethalDamage_KillsTheTarget()
    {
        World world = CreateWorld(new Point(3, 1));
        _caster.AlterAttribute(CharacterAttribute.Intelligence, 100, _eventBag);

        _ability.Cast(_caster, new Point(3, 1), world, _eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(_target));
        Assert.Contains(_eventBag.Events, x => x is CharacterDiedEvent died && died.Character == _target);
        Assert.True(_eventBag.Events.FindIndex(x => x is SparkAbilityEvent) < _eventBag.Events.FindIndex(x => x is CharacterDiedEvent));
    }

    [Fact]
    public void CastTileTargetAbilityAction_PaysTheCostsAndCastsTheSpark()
    {
        World world = CreateWorld(new Point(3, 1));
        _caster.AlterResourceMaxValue(CharacterResource.RedMana, 5, _eventBag);
        _caster.AlterResourceCurrentValue(CharacterResource.RedMana, 5, _eventBag);
        CastTileTargetAbilityAction action = new CastTileTargetAbilityAction(_ability, new Point(3, 1), _target);

        Assert.IsType<NotEnoughSkillResult>(action.Validate(_caster, world));
        _caster.AlterBonusSkill(CharacterSkill.RedMagic, 1, _eventBag);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_caster, world));
        _caster.PerformAction(action, world, _eventBag);

        Assert.Equal(80, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(4, _caster.GetResourceCurrentValue(CharacterResource.RedMana));
    }

    [Theory]
    [InlineData(Tile.StoneWall)]
    [InlineData(Tile.DenseUnderbrush)]
    [InlineData(Tile.Door)]
    public void CastTileTargetAbilityAction_TargetBehindSomethingOpaque_IsOutOfLineOfSightForHeroAndNpcs(Tile obstacle)
    {
        World world = new TestWorldBuilder().WithInhabitant(_caster, new Point(1, 1))
                                            .WithInhabitant(_target, new Point(3, 1))
                                            .WithTile(new Point(2, 1), obstacle)
                                            .Build();

        _caster.AlterBonusSkill(CharacterSkill.RedMagic, 1, _eventBag);
        _target.AlterBonusSkill(CharacterSkill.RedMagic, 1, _eventBag);
        Assert.IsType<OutOfLineOfSightResult>(new CastTileTargetAbilityAction(_ability, new Point(3, 1)).Validate(_caster, world));
        Assert.IsType<OutOfLineOfSightResult>(new CastTileTargetAbilityAction(_ability, new Point(1, 1)).Validate(_target, world));
    }

    [Fact]
    public void CastTileTargetAbilityAction_VisibleButTooFar_IsOutOfRange()
    {
        World world = CreateWorld(new Point(5, 1));

        _caster.AlterBonusSkill(CharacterSkill.RedMagic, 1, _eventBag);
        Assert.IsType<OutOfRangeResult>(new CastTileTargetAbilityAction(_ability, new Point(5, 1)).Validate(_caster, world));
    }
}
