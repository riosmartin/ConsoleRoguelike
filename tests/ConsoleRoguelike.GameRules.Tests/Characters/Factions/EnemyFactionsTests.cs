namespace ConsoleRoguelike.GameRules.Tests.Characters.Factions;

/// <summary>
/// The factions a character is always hostile to, whatever anyone did.
/// </summary>
public class EnemyFactionsTests
{
    private readonly TestCreature _bandit = new TestCreature("Bandit");
    private readonly TestCreature _citizen = new TestCreature("Citizen");
    private readonly World _world;

    public EnemyFactionsTests()
    {
        _bandit.AddFaction(CharacterFaction.Criminal);
        _citizen.AddFaction(CharacterFaction.Citizen);
        _world = new TestWorldBuilder().WithInhabitant(_bandit, new Point(1, 1)).WithInhabitant(_citizen, new Point(5, 5)).Build();
    }

    [Fact]
    public void NewCharacter_HasNoEnemyFactions()
    {
        Assert.Empty(_bandit.EnemyFactions);
        Assert.False(_bandit.IsEnemy(_citizen));
        Assert.False(_bandit.IsHostileTo(_citizen, _world));
    }

    [Fact]
    public void AddAndRemoveEnemyFaction_UpdateTheEnemyFactions()
    {
        _bandit.AddEnemyFaction(CharacterFaction.Citizen);
        _bandit.AddEnemyFaction(CharacterFaction.Player);

        Assert.True(_bandit.HasEnemyFaction(CharacterFaction.Citizen));
        Assert.Equal(new[] { CharacterFaction.Citizen, CharacterFaction.Player }.OrderBy(x => x), _bandit.EnemyFactions.OrderBy(x => x));

        _bandit.RemoveEnemyFaction(CharacterFaction.Citizen);

        Assert.False(_bandit.HasEnemyFaction(CharacterFaction.Citizen));
        Assert.Equal(new[] { CharacterFaction.Player }, _bandit.EnemyFactions);
    }

    [Fact]
    public void CharacterOfAnEnemyFaction_IsAnEnemyAndTheCharacterIsHostileToIt()
    {
        _bandit.AddEnemyFaction(CharacterFaction.Citizen);

        Assert.True(_bandit.IsEnemy(_citizen));
        Assert.True(_bandit.IsHostileTo(_citizen, _world));
    }

    [Fact]
    public void Hostility_IsNotMutual()
    {
        _bandit.AddEnemyFaction(CharacterFaction.Citizen);

        Assert.False(_citizen.IsEnemy(_bandit));
        Assert.False(_citizen.IsHostileTo(_bandit, _world));
    }

    [Fact]
    public void CharacterOfAnEnemyFaction_IsAnEnemyEvenIfItSharesAnotherFaction()
    {
        _bandit.AddEnemyFaction(CharacterFaction.Citizen);
        _citizen.AddFaction(CharacterFaction.Criminal);

        Assert.True(_bandit.IsEnemy(_citizen));
    }

    [Fact]
    public void HostilityToEnemyFactions_DoesNotEndWhenThePlayerLeavesTheMap()
    {
        _bandit.AddEnemyFaction(CharacterFaction.Citizen);

        _bandit.OnPlayerLeftMap();

        Assert.True(_bandit.IsHostileTo(_citizen, _world));
    }

    [Fact]
    public void RemovingTheEnemyFaction_EndsTheHostility()
    {
        _bandit.AddEnemyFaction(CharacterFaction.Citizen);

        _bandit.RemoveEnemyFaction(CharacterFaction.Citizen);

        Assert.False(_bandit.IsHostileTo(_citizen, _world));
    }

    [Fact]
    public void PersonalHostility_StillCountsWithoutEnemyFactions()
    {
        _citizen.BecomeHostileTo(_bandit, new EventBag());

        Assert.False(_citizen.IsEnemy(_bandit));
        Assert.True(_citizen.IsHostileTo(_bandit, _world));
    }
}
