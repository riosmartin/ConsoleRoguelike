namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// The factions of each Demo character, and the hostility caused by the Demo attacks.
/// </summary>
public class CharacterFactionsTests
{
    private static readonly Point HeroPosition = new Point(1, 1);
    private static readonly Point TargetPosition = new Point(1, 2);

    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly Blacksmith _blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");

    private World CreateWorld(Character target)
    {
        return new TestWorldBuilder().WithInhabitant(_hero, HeroPosition).WithInhabitant(target, TargetPosition).Build();
    }

    [Fact]
    public void EveryCharacter_HasItsEnemyFactions()
    {
        Assert.Equal(new[] { CharacterFaction.Criminal, CharacterFaction.Wilderness }.OrderBy(x => x), _hero.EnemyFactions.OrderBy(x => x));
        Assert.Equal(new[] { CharacterFaction.Player, CharacterFaction.Citizen }.OrderBy(x => x), new Bandit(Guid.NewGuid(), "Bandit").EnemyFactions.OrderBy(x => x));
        Assert.Equal(new[] { CharacterFaction.Criminal }, new Guard(Guid.NewGuid(), "Guard").EnemyFactions);
        Assert.Equal(new[] { CharacterFaction.Prey }, new Wolf(Guid.NewGuid()).EnemyFactions);
        Assert.Empty(_blacksmith.EnemyFactions);
        Assert.Empty(TestCharacters.CreateCitizen().EnemyFactions);
        Assert.Empty(new Bunny(Guid.NewGuid()).EnemyFactions);
        Assert.Empty(new GiantRat(Guid.NewGuid()).EnemyFactions);
    }

    [Fact]
    public void EveryCharacter_HasItsFactions()
    {
        Assert.Equal(new[] { CharacterFaction.Player }, _hero.Factions);
        Assert.Equal(new[] { CharacterFaction.Citizen }, _blacksmith.Factions);
        Assert.Equal(new[] { CharacterFaction.Citizen }, TestCharacters.CreateCitizen().Factions);
        Assert.Equal(new[] { CharacterFaction.Citizen }, new Guard(Guid.NewGuid(), "Guard").Factions);
        Assert.Equal(new[] { CharacterFaction.Criminal }, new Bandit(Guid.NewGuid(), "Bandit").Factions);
        Assert.Equal(new[] { CharacterFaction.Wilderness, CharacterFaction.Hunter }, new Wolf(Guid.NewGuid()).Factions);
        Assert.Equal(new[] { CharacterFaction.Wilderness, CharacterFaction.Prey }, new Bunny(Guid.NewGuid()).Factions);
        Assert.Equal(new[] { CharacterFaction.Wilderness }, new GiantRat(Guid.NewGuid()).Factions);
    }

    [Fact]
    public void Spark_OnTheBlacksmith_SetsHimAndTheCitizensAgainstThePlayer()
    {
        World world = CreateWorld(_blacksmith);

        new SparkAbility().Cast(_hero, TargetPosition, world, _eventBag);

        Assert.True(_blacksmith.IsHostileTo(_hero, world));
        Assert.True(world.IsFactionHostileTo(CharacterFaction.Citizen, CharacterFaction.Player));
    }

    [Fact]
    public void Spark_OnTheHeroItself_ChangesNoHostility()
    {
        World world = CreateWorld(_blacksmith);

        new SparkAbility().Cast(_hero, HeroPosition, world, _eventBag);

        Assert.True(_hero.GetResourceCurrentValue(CharacterResource.Hp) < 100);
        Assert.False(_hero.IsHostileTo(_hero, world));
        Assert.False(_blacksmith.IsHostileTo(_hero, world));
        Assert.False(world.IsFactionHostileTo(CharacterFaction.Citizen, CharacterFaction.Player));
    }

    [Fact]
    public void Attack_OnABandit_OnlyTheBanditBecomesHostile()
    {
        Bandit bandit = new Bandit(Guid.NewGuid(), "Bandit");
        World world = CreateWorld(bandit);

        new MeleeAttackAction(TargetPosition).Perform(_hero, world, _eventBag);

        Assert.True(bandit.IsHostileTo(_hero, world));
        Assert.False(world.IsFactionHostileTo(CharacterFaction.Citizen, CharacterFaction.Player));
    }

    [Fact]
    public void OnHitEffect_CausesHostility()
    {
        World world = CreateWorld(_blacksmith);

        new DealDamageOnHitEffect(DamageType.Magical, 5).Apply(_hero, _blacksmith, world, _eventBag);

        Assert.True(_blacksmith.IsHostileTo(_hero, world));
        Assert.True(world.IsFactionHostileTo(CharacterFaction.Citizen, CharacterFaction.Player));
    }
}
