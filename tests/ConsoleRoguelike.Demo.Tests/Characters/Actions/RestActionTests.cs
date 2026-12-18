namespace ConsoleRoguelike.Demo.Tests.Characters.Actions;

public class RestActionTests
{
    private readonly Innkeeper _innkeeper = new Innkeeper(Guid.NewGuid(), "Marla");
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly World _world;
    private readonly EventBag _eventBag = new EventBag();

    public RestActionTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_hero, new Point(5, 5)).WithInhabitant(_innkeeper, new Point(6, 5)).Build();
        _world.CurrentMap.Premises.Add(new Premises("Inn", _innkeeper.Id, new() { new(5, 5), new(6, 5) }, new(), new(), true));
        _hero.AlterGold(200 - _hero.Gold, _eventBag);
        foreach (CharacterResource resource in Enum.GetValues<CharacterResource>())
        {
            _hero.AlterResourceMaxValue(resource, 10, _eventBag);
            _hero.AlterResourceCurrentValue(resource, _hero.GetResourceMaxValue(resource), _eventBag);
        }
    }

    private ActionResult Validate()
    {
        return new RestAction(_innkeeper).Validate(_hero, _world);
    }

    [Fact]
    public void Perform_RecoversAllHpAndManaForEightHours_AndAdvancesOnlyTheClock()
    {
        CharacterResource[] recovered = { CharacterResource.Hp, CharacterResource.RedMana, CharacterResource.BlueMana, CharacterResource.GreenMana, CharacterResource.BlackMana };
        foreach (CharacterResource resource in recovered.Append(CharacterResource.Food))
        {
            _hero.AlterResourceCurrentValue(resource, -7, _eventBag);
        }
        int food = _hero.GetResourceCurrentValue(CharacterResource.Food);
        int round = _world.CurrentRound;

        Assert.IsType<SuccessfulActionResult>(Validate());
        new RestAction(_innkeeper).Perform(_hero, _world, _eventBag);

        Assert.All(recovered, x => Assert.Equal(_hero.GetResourceMaxValue(x), _hero.GetResourceCurrentValue(x)));
        Assert.Equal(food, _hero.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(round + 8 * WorldClock.RoundsPerHour, _world.CurrentRound);
        Assert.Equal((176, 24), (_hero.Gold, _innkeeper.Gold));
        Assert.Equal(24, Assert.Single(_eventBag.Events.OfType<CharacterRestedEvent>()).Price);
        Assert.Empty(new RestAction(_innkeeper).GetActionCosts(_hero));
    }

    [Theory]
    [InlineData(CharacterResource.Hp)]
    [InlineData(CharacterResource.RedMana)]
    [InlineData(CharacterResource.BlueMana)]
    [InlineData(CharacterResource.GreenMana)]
    [InlineData(CharacterResource.BlackMana)]
    public void Validate_AnyOfThemMissing_IsEnough(CharacterResource resource)
    {
        _hero.AlterResourceCurrentValue(resource, -1, _eventBag);

        Assert.IsType<SuccessfulActionResult>(Validate());
    }

    [Fact]
    public void Validate_NothingToRecover_StillAllowsRest()
    {
        _hero.AlterResourceCurrentValue(CharacterResource.Food, -5, _eventBag);

        Assert.IsType<SuccessfulActionResult>(Validate());
        Assert.Equal(200, _hero.Gold);
    }

    [Theory]
    [InlineData(23, typeof(PartyMemberCannotPayRestResult))]
    [InlineData(24, typeof(SuccessfulActionResult))]
    public void Validate_NeedsThePrice(int gold, Type expected)
    {
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -1, _eventBag);
        _hero.AlterGold(gold - _hero.Gold, _eventBag);

        Assert.IsType(expected, Validate());
    }

    [Fact]
    public void Validate_TheInnkeeperLeftTheMap_IsInvalid()
    {
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -7, _eventBag);
        Assert.IsType<SuccessfulActionResult>(Validate());

        _world.RemoveCharacter(_innkeeper);

        Assert.IsType<InvalidTargetResult>(Validate());
    }

    [Fact]
    public void Validate_AWantedGuest_IsInvalid()
    {
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -7, _eventBag);

        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        Assert.IsType<InvalidTargetResult>(Validate());
    }
}
