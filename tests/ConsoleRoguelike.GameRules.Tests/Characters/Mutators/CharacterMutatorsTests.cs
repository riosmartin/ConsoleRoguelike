namespace ConsoleRoguelike.GameRules.Tests.Characters.Mutators;

public class CharacterMutatorsTests
{
    private readonly TestCreature _character = new TestCreature(maxHp: 100);
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Constructors_ZeroValue_ThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new AttributeMutator(CharacterAttribute.Strength, 0));
        Assert.Throws<ArgumentException>(() => new BonusSkillMutator(CharacterSkill.Swords, 0));
        Assert.Throws<ArgumentException>(() => new StatMutator(CharacterStat.Dodge, 0));
        Assert.Throws<ArgumentException>(() => new CurrentResourceValueMutator(CharacterResource.Hp, 0));
        Assert.Throws<ArgumentException>(() => new MaxResourceValueMutator(CharacterResource.Hp, 0));
    }

    [Fact]
    public void Constructors_AssignTargetAndValue()
    {
        AttributeMutator attributeMutator = new AttributeMutator(CharacterAttribute.Agility, -2);
        BonusSkillMutator bonusSkillMutator = new BonusSkillMutator(CharacterSkill.Bows, 4);
        StatMutator statMutator = new StatMutator(CharacterStat.MeleeHit, 3);
        CurrentResourceValueMutator currentResourceMutator = new CurrentResourceValueMutator(CharacterResource.Food, 5);
        MaxResourceValueMutator maxResourceMutator = new MaxResourceValueMutator(CharacterResource.RedMana, 6);

        Assert.Equal(CharacterAttribute.Agility, attributeMutator.Attribute);
        Assert.Equal(-2, attributeMutator.Value);
        Assert.Equal(CharacterSkill.Bows, bonusSkillMutator.Skill);
        Assert.Equal(4, bonusSkillMutator.Value);
        Assert.Equal(CharacterStat.MeleeHit, statMutator.Stat);
        Assert.Equal(3, statMutator.Value);
        Assert.Equal(CharacterResource.Food, currentResourceMutator.Resource);
        Assert.Equal(5, currentResourceMutator.Value);
        Assert.Equal(CharacterResource.RedMana, maxResourceMutator.Resource);
        Assert.Equal(6, maxResourceMutator.Value);
    }

    [Fact]
    public void AttributeMutator_MutateAndUnmutate_AlterTheAttributeAndItsDerivedStats()
    {
        AttributeMutator mutator = new AttributeMutator(CharacterAttribute.Strength, 2);

        mutator.Mutate(_character, _eventBag);
        Assert.Equal(2, _character.GetAttribute(CharacterAttribute.Strength));
        Assert.Equal(2, _character.GetStat(CharacterStat.ThrowingPower));

        mutator.Unmutate(_character, _eventBag);
        Assert.Equal(0, _character.GetAttribute(CharacterAttribute.Strength));
        Assert.Equal(0, _character.GetStat(CharacterStat.ThrowingPower));
    }

    [Fact]
    public void BonusSkillMutator_MutateAndUnmutate_AlterTheBonusSkill()
    {
        BonusSkillMutator mutator = new BonusSkillMutator(CharacterSkill.Persuasion, 5);

        mutator.Mutate(_character, _eventBag);
        Assert.Equal(5, _character.GetBonusSkill(CharacterSkill.Persuasion));
        Assert.Equal(5, _character.GetSkill(CharacterSkill.Persuasion));

        mutator.Unmutate(_character, _eventBag);
        Assert.Equal(0, _character.GetBonusSkill(CharacterSkill.Persuasion));
    }

    [Fact]
    public void StatMutator_MutateAndUnmutate_RestoresTheOriginalStat()
    {
        StatMutator mutator = new StatMutator(CharacterStat.Dodge, 3);

        mutator.Mutate(_character, _eventBag);
        Assert.Equal(3, _character.GetStat(CharacterStat.Dodge));

        mutator.Unmutate(_character, _eventBag);
        Assert.Equal(0, _character.GetStat(CharacterStat.Dodge));
    }

    [Fact]
    public void StatMutator_RepeatedCycles_DoNotAccumulate()
    {
        StatMutator mutator = new StatMutator(CharacterStat.MeleeCrit, 4);

        for (int i = 0; i < 3; i++)
        {
            mutator.Mutate(_character, _eventBag);
            mutator.Unmutate(_character, _eventBag);
        }

        Assert.Equal(0, _character.GetStat(CharacterStat.MeleeCrit));
    }

    [Fact]
    public void CurrentResourceValueMutator_MutateAndUnmutate_AlterTheCurrentValue()
    {
        CurrentResourceValueMutator mutator = new CurrentResourceValueMutator(CharacterResource.Hp, -10);

        mutator.Mutate(_character, _eventBag);
        Assert.Equal(90, _character.GetResourceCurrentValue(CharacterResource.Hp));

        mutator.Unmutate(_character, _eventBag);
        Assert.Equal(100, _character.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void MaxResourceValueMutator_MutateAndUnmutate_AlterTheMaxValue()
    {
        MaxResourceValueMutator mutator = new MaxResourceValueMutator(CharacterResource.Hp, 10);

        mutator.Mutate(_character, _eventBag);
        Assert.Equal(110, _character.GetResourceMaxValue(CharacterResource.Hp));

        mutator.Unmutate(_character, _eventBag);
        Assert.Equal(100, _character.GetResourceMaxValue(CharacterResource.Hp));
    }

    [Fact]
    public void MaxResourceValueMutator_ReducingTheMaxBelowTheCurrentValue_ClampsTheCurrentValue()
    {
        MaxResourceValueMutator mutator = new MaxResourceValueMutator(CharacterResource.Hp, -10);

        mutator.Mutate(_character, _eventBag);

        Assert.Equal(90, _character.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(90, _character.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void MaxResourceValueMutator_UnmutatingABonusAtFullValue_ReturnsToTheOriginalMaxAndCurrentValue()
    {
        MaxResourceValueMutator mutator = new MaxResourceValueMutator(CharacterResource.Hp, 10);
        mutator.Mutate(_character, _eventBag);
        _character.AlterResourceCurrentValue(CharacterResource.Hp, 10, _eventBag);

        mutator.Unmutate(_character, _eventBag);

        Assert.Equal(100, _character.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(100, _character.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void Mutators_EmitEventsForEveryChange()
    {
        new StatMutator(CharacterStat.Dodge, 1).Mutate(_character, _eventBag);
        new MaxResourceValueMutator(CharacterResource.RedMana, 1).Mutate(_character, _eventBag);
        new CurrentResourceValueMutator(CharacterResource.Hp, -1).Mutate(_character, _eventBag);

        Assert.Collection(_eventBag.Events,
                          x => Assert.IsType<CharacterStatChangedEvent>(x),
                          x => Assert.IsType<CharacterResourceMaxValueChangedEvent>(x),
                          x => Assert.IsType<CharacterResourceCurrentValueChangedEvent>(x));
    }
}
