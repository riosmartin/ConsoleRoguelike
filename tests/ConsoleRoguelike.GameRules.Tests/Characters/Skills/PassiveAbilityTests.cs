using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.GameRules.Tests.Characters.Skills;

public class PassiveAbilityTests
{
    private class EvasionPassive : PassiveAbility
    {
        public CharacterSkill ParentSkill => CharacterSkill.Athletics;
        public int MinimumSkillRequired => 15;
        public IReadOnlyList<CharacterMutator> Mutations { get; } = new CharacterMutator[]
        {
            new BonusSkillMutator(CharacterSkill.Swords, 3),
            new MaxResourceValueMutator(CharacterResource.Hp, 10)
        };
    }

    [Fact]
    public void ExternalBonusSupportsChain_AndRemovingItRemovesMutualSupport()
    {
        TestPlayer player = new();
        EventBag events = new();
        var swords = new TestPassive();
        var evasion = new EvasionPassive();
        player.BindAbilities(new CharacterAbilities(new CharacterAbility[] { swords, evasion }.ToDictionary(x => x.GetType())), events);
        player.AlterBaseSkill(CharacterSkill.Swords, 18, events);
        player.AlterBaseSkill(CharacterSkill.Athletics, 10, events);
        int hp = player.GetResourceMaxValue(CharacterResource.Hp);

        player.AlterBonusSkill(CharacterSkill.Swords, 2, events);

        Assert.True(player.IsPassiveActive(swords));
        Assert.True(player.IsPassiveActive(evasion));
        Assert.Equal(23, player.GetSkill(CharacterSkill.Swords));
        Assert.Equal(15, player.GetSkill(CharacterSkill.Athletics));
        Assert.Equal(hp + 10, player.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(hp, player.GetResourceCurrentValue(CharacterResource.Hp));
        player.AlterResourceCurrentValue(CharacterResource.Hp, 10, events);

        player.AlterBonusSkill(CharacterSkill.Swords, -2, events);

        Assert.False(player.IsPassiveActive(swords));
        Assert.False(player.IsPassiveActive(evasion));
        Assert.Equal(18, player.GetSkill(CharacterSkill.Swords));
        Assert.Equal(10, player.GetSkill(CharacterSkill.Athletics));
        Assert.Equal(hp, player.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(hp, player.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(4, events.Events.OfType<PassiveAbilityChangedEvent>().Count());
    }
}