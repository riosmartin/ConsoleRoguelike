using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters.Mutators;

namespace ConsoleRoguelike.Application.Tests.Screens.Utils;

public class CharacterMutatorExtensionsTests
{
    private static readonly GameIdentities Identities = GameIdentities.Instance;

    public static TheoryData<CharacterMutator, string> MutatorStrings => new TheoryData<CharacterMutator, string>
    {
        { new BonusSkillMutator(CharacterSkill.Swords, 3), $"+3 {Identities.SkillIdentityProvider.Get(CharacterSkill.Swords).Name}" },
        { new BonusSkillMutator(CharacterSkill.Swords, -2), $"-2 {Identities.SkillIdentityProvider.Get(CharacterSkill.Swords).Name}" },
        { new AttributeMutator(CharacterAttribute.Strength, 1), $"+1 {Identities.CharacterAttributeIdentityProvider.Get(CharacterAttribute.Strength).Name}" },
        { new AttributeMutator(CharacterAttribute.Agility, -1), $"-1 {Identities.CharacterAttributeIdentityProvider.Get(CharacterAttribute.Agility).Name}" },
        { new CurrentResourceValueMutator(CharacterResource.Hp, 5), $"+5 {Identities.CharacterResourceIdentityProvider.Get(CharacterResource.Hp).Name}" },
        { new CurrentResourceValueMutator(CharacterResource.Food, -4), $"-4 {Identities.CharacterResourceIdentityProvider.Get(CharacterResource.Food).Name}" },
        { new MaxResourceValueMutator(CharacterResource.RedMana, 7), $"+7 {Identities.CharacterResourceIdentityProvider.Get(CharacterResource.RedMana).Name}" },
        { new MaxResourceValueMutator(CharacterResource.BlueMana, -6), $"-6 {Identities.CharacterResourceIdentityProvider.Get(CharacterResource.BlueMana).Name}" },
        { new StatMutator(CharacterStat.Dodge, 15), $"+15 {Identities.StatIdentityProvider.Get(CharacterStat.Dodge).Name}" },
        { new StatMutator(CharacterStat.MeleeHit, -3), $"-3 {Identities.StatIdentityProvider.Get(CharacterStat.MeleeHit).Name}" },
    };

    [Theory]
    [MemberData(nameof(MutatorStrings))]
    public void GetString_ShowsTheSignedValueAndTheIdentityName(CharacterMutator mutator, string expected)
    {
        Assert.Equal(expected, mutator.GetString());
    }

    public static TheoryData<CharacterMutator, bool> MutatorSigns => new TheoryData<CharacterMutator, bool>
    {
        { new BonusSkillMutator(CharacterSkill.Bows, 1), true },
        { new BonusSkillMutator(CharacterSkill.Bows, -1), false },
        { new AttributeMutator(CharacterAttribute.Vitality, 2), true },
        { new AttributeMutator(CharacterAttribute.Vitality, -2), false },
        { new CurrentResourceValueMutator(CharacterResource.Hp, 3), true },
        { new CurrentResourceValueMutator(CharacterResource.Hp, -3), false },
        { new MaxResourceValueMutator(CharacterResource.Hp, 4), true },
        { new MaxResourceValueMutator(CharacterResource.Hp, -4), false },
        { new StatMutator(CharacterStat.Stealth, 5), true },
        { new StatMutator(CharacterStat.Stealth, -5), false },
    };

    [Theory]
    [MemberData(nameof(MutatorSigns))]
    public void GetTextColor_IsGreenForBonusesAndRedForPenalties(CharacterMutator mutator, bool isBonus)
    {
        Assert.Equal(isBonus ? Color.AnsiGreenBright : Color.AnsiRedBright, mutator.GetTextColor());
    }

    [Fact]
    public void UnknownMutatorKind_Throws()
    {
        UnknownTestCharacterMutator mutator = new UnknownTestCharacterMutator();

        Assert.Throws<Exception>(() => mutator.GetString());
        Assert.Throws<Exception>(() => mutator.GetTextColor());
    }
}
