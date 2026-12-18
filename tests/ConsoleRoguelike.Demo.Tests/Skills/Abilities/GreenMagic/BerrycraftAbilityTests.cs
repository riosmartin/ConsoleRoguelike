namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities.GreenMagic;

public class BerrycraftAbilityTests
{
    private const int Iterations = 400;

    private readonly EventBag _eventBag = new EventBag();
    private readonly BerrycraftAbility _ability = new BerrycraftAbility();
    private readonly Hero _caster = TestCharacters.CreateHero();
    private readonly World _world = new TestWorldBuilder().Build();

    private BaseBerry CastAndGetBerry(Hero caster = null)
    {
        caster ??= _caster;
        EventBag eventBag = new EventBag();
        _ability.Cast(caster, _world, eventBag);
        BerrycraftAbilityEvent berrycraftEvent = Assert.Single(eventBag.Events.OfType<BerrycraftAbilityEvent>());
        caster.RemoveItem(berrycraftEvent.CreatedBerry);
        return berrycraftEvent.CreatedBerry;
    }

    [Fact]
    public void Ability_IsAGreenMagicSelfAbility()
    {
        Assert.Equal(CharacterSkill.GreenMagic, _ability.ParentSkill);
        Assert.Equal(1, _ability.MinimumSkillRequired);
        Assert.Equal(5, _ability.Cooldown);
        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.GreenMana, 1 } }, _ability.AbilityCosts);
        Assert.True(_ability.ConsumesTurn);
    }

    [Fact]
    public void ValidateCasting_Humanoid_Succeeds()
    {
        Assert.IsType<SuccessfulActionResult>(_ability.ValidateCasting(_caster, _world));
    }

    [Fact]
    public void ValidateCasting_NonHumanoid_ReturnsInvalidPerformer()
    {
        TestCreature creature = new TestCreature();

        Assert.Equal(new InvalidPerformerResult(creature), _ability.ValidateCasting(creature, _world));
    }

    [Fact]
    public void Cast_AddsTheCreatedBerryToTheInventoryAndEmitsAnEvent()
    {
        _ability.Cast(_caster, _world, _eventBag);

        BaseBerry berry = Assert.IsAssignableFrom<BaseBerry>(Assert.Single(_caster.GetItems()));
        Assert.Equal(new BerrycraftAbilityEvent(_caster, berry), Assert.Single(_eventBag.Events.OfType<BerrycraftAbilityEvent>()));
        Assert.Equal(16, Assert.Single(_eventBag.Events.OfType<CharacterSkillXpChangedEvent>()).Delta);
        Assert.Equal(100, berry.Condition.CurrentValue);
    }

    [Fact]
    public void Cast_CreatesEveryColoredBerryOverTime()
    {
        HashSet<Type> berryTypes = new HashSet<Type>();

        for (int i = 0; i < Iterations && berryTypes.Count < 4; i++)
        {
            berryTypes.Add(CastAndGetBerry().GetType());
        }

        Assert.Equal(new[] { typeof(BlackBerry), typeof(BlueBerry), typeof(GreenBerry), typeof(RedBerry) }.OrderBy(x => x.Name), berryTypes.OrderBy(x => x.Name));
    }

    [Theory]
    [InlineData(0, 25, 49)]
    [InlineData(40, 45, 69)]
    public void Cast_BerryQualityGrowsWithGreenMagic(int greenMagic, int minQuality, int maxQuality)
    {
        for (int i = 0; i < Iterations; i++)
        {
            Hero caster = TestCharacters.CreateHero();
            if (greenMagic != 0)
                caster.AlterBonusSkill(CharacterSkill.GreenMagic, greenMagic, _eventBag);
            Assert.InRange(CastAndGetBerry(caster).Quality.CurrentValue, minQuality, maxQuality);
        }
    }

    [Fact]
    public void Cast_BerryQualityIsCappedAtTheMaximum()
    {
        _caster.AlterBonusSkill(CharacterSkill.GreenMagic, 200, _eventBag);

        for (int i = 0; i < 50; i++)
        {
            Assert.Equal(100, CastAndGetBerry().Quality.CurrentValue);
        }
    }
}
