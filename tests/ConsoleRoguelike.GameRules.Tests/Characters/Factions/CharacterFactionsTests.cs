namespace ConsoleRoguelike.GameRules.Tests.Characters.Factions;

/// <summary>
/// The factions a <see cref="BaseCharacter"/> belongs to.
/// </summary>
public class CharacterFactionsTests
{
    private readonly TestCreature _character = new TestCreature();

    [Fact]
    public void Factions_NewCharacter_HasNone()
    {
        Assert.Empty(_character.Factions);
        Assert.False(_character.HasFaction(CharacterFaction.Player));
    }

    [Fact]
    public void AddFaction_SeveralFactions_BelongsToAllOfThem()
    {
        _character.AddFaction(CharacterFaction.Wilderness);
        _character.AddFaction(CharacterFaction.Criminal);

        Assert.Equal(new[] { CharacterFaction.Wilderness, CharacterFaction.Criminal }, _character.Factions);
        Assert.True(_character.HasFaction(CharacterFaction.Wilderness));
        Assert.True(_character.HasFaction(CharacterFaction.Criminal));
        Assert.False(_character.HasFaction(CharacterFaction.Citizen));
    }

    [Fact]
    public void AddFaction_SameFactionTwice_IsKeptOnce()
    {
        _character.AddFaction(CharacterFaction.Prey);
        _character.AddFaction(CharacterFaction.Prey);

        Assert.Single(_character.Factions);
    }

    [Fact]
    public void RemoveFaction_OnlyRemovesThatFaction()
    {
        _character.AddFaction(CharacterFaction.Wilderness);
        _character.AddFaction(CharacterFaction.Prey);

        _character.RemoveFaction(CharacterFaction.Prey);

        Assert.Equal(new[] { CharacterFaction.Wilderness }, _character.Factions);
    }
}
