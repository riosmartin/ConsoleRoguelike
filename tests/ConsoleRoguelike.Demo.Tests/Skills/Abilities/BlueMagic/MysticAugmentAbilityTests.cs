namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities.BlueMagic;

public class MysticAugmentAbilityTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly MysticAugmentAbility _ability = new MysticAugmentAbility();
    private readonly Hero _caster = TestCharacters.CreateHero();
    private readonly World _world = new TestWorldBuilder().Build();

    private static RedPotion CreatePotion(int quality = 40)
    {
        return new RedPotion(Guid.NewGuid(), new ItemCondition(50), new ItemQuality(quality));
    }

    [Fact]
    public void Ability_IsABlueMagicItemAbility()
    {
        Assert.Equal(CharacterSkill.BlueMagic, _ability.ParentSkill);
        Assert.Equal(1, _ability.MinimumSkillRequired);
        Assert.Equal(60, _ability.Cooldown);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.BlueMana, 1 } }, _ability.AbilityCosts);
        Assert.True(_ability.ConsumesTurn);
    }

    [Theory]
    [InlineData(0, 0, 5)]
    [InlineData(20, 50, 15)]
    public void GetAdjustedQualityImprovement_ScalesWithIntelligenceAndBlueMagic(int intelligence, int blueMagic, int expected)
    {
        if (intelligence != 0)
            _caster.AlterAttribute(CharacterAttribute.Intelligence, intelligence, _eventBag);
        if (blueMagic != 0)
            _caster.AlterBonusSkill(CharacterSkill.BlueMagic, blueMagic, _eventBag);

        Assert.Equal(expected, _ability.GetAdjustedQualityImprovement(_caster));
    }

    [Fact]
    public void ValidateTargetItem_OnlyAcceptsPotionsAndWands()
    {
        Assert.True(_ability.ValidateTargetItem(CreatePotion()));
        Assert.True(_ability.ValidateTargetItem(new SparkWand(Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50))));
        Assert.False(_ability.ValidateTargetItem(new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0))));
        Assert.False(_ability.ValidateTargetItem(new LongSword(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron)));
    }

    [Fact]
    public void ValidateCasting_Humanoid_Succeeds()
    {
        Assert.IsType<SuccessfulActionResult>(_ability.ValidateCasting(_caster, CreatePotion(), _world));
    }

    [Fact]
    public void ValidateCasting_NonHumanoid_ReturnsInvalidPerformer()
    {
        TestCreature creature = new TestCreature();

        Assert.Equal(new InvalidPerformerResult(creature), _ability.ValidateCasting(creature, CreatePotion(), _world));
    }

    [Fact]
    public void Cast_ImprovesTheItemQualityAndEmitsAnEvent()
    {
        RedPotion potion = CreatePotion(quality: 40);

        _ability.Cast(_caster, potion, _world, _eventBag);

        Assert.Equal(45, potion.Quality.CurrentValue);
        Assert.Equal(new MysticAugmentAbilityEvent(_caster, potion, 5), Assert.Single(_eventBag.Events.OfType<MysticAugmentAbilityEvent>()));
        Assert.Equal(16, Assert.Single(_eventBag.Events.OfType<CharacterSkillXpChangedEvent>()).Delta);
    }

    [Fact]
    public void Cast_QualityIsCappedAtTheMaximum()
    {
        RedPotion potion = CreatePotion(quality: 98);

        _ability.Cast(_caster, potion, _world, _eventBag);

        Assert.Equal(100, potion.Quality.CurrentValue);
    }

    [Fact]
    public void Cast_QualityAlreadyMaximum_GrantsQuarterXp()
    {
        _ability.Cast(_caster, CreatePotion(100), _world, _eventBag);

        Assert.Equal(4, Assert.Single(_eventBag.Events.OfType<CharacterSkillXpChangedEvent>()).Delta);
    }
}
