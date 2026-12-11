namespace ConsoleRoguelike.GameRules.Tests.Characters.Skills;

public class CharacterAbilitiesTests
{
    private readonly TestAbility _swordsAbility = new TestAbility(CharacterSkill.Swords);
    private readonly OtherTestAbility _redMagicAbility = new OtherTestAbility(CharacterSkill.RedMagic);

    private CharacterAbilities CreateAbilities()
    {
        return new CharacterAbilities(new Dictionary<Type, CharacterAbility>
        {
            { typeof(TestAbility), _swordsAbility },
            { typeof(OtherTestAbility), _redMagicAbility },
        });
    }

    [Fact]
    public void GetAllAbilities_ReturnsEveryAbility()
    {
        Assert.Equal(new CharacterAbility[] { _swordsAbility, _redMagicAbility }, CreateAbilities().GetAllAbilities());
    }

    [Fact]
    public void GetAllAbilities_ReturnsACopy()
    {
        CharacterAbilities abilities = CreateAbilities();

        List<CharacterAbility> result = (List<CharacterAbility>)abilities.GetAllAbilities();
        result.Clear();

        Assert.Equal(2, abilities.GetAllAbilities().Count());
    }

    [Fact]
    public void GetAbilitiesForSkill_ReturnsAbilitiesOfThatSkill()
    {
        Assert.Equal(new CharacterAbility[] { _redMagicAbility }, CreateAbilities().GetAbilitiesForSkill(CharacterSkill.RedMagic));
        Assert.Empty(CreateAbilities().GetAbilitiesForSkill(CharacterSkill.Axes));
    }

    [Fact]
    public void AddAbility_RegistersTheAbilityByItsType()
    {
        CharacterAbilities abilities = new CharacterAbilities(new Dictionary<Type, CharacterAbility>());

        abilities.AddAbility(_swordsAbility);

        Assert.Equal(new CharacterAbility[] { _swordsAbility }, abilities.GetAbilitiesForSkill(CharacterSkill.Swords));
    }

    [Fact]
    public void AddAbility_SameTypeTwice_ThrowsArgumentException()
    {
        CharacterAbilities abilities = CreateAbilities();

        Assert.Throws<ArgumentException>(() => abilities.AddAbility(new TestAbility(CharacterSkill.Axes)));
    }

    [Fact]
    public void GetAbility_ConcreteAbilityType_ThrowsArgumentException()
    {
        // Behaviour confirmed as intended (docs/Architecture.md §9.2, #4).
        Assert.Throws<ArgumentException>(() => CreateAbilities().GetAbility(typeof(TestAbility)));
    }
}
