using ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;

namespace ConsoleRoguelike.GameRules.Tests.Characters.Skills;

public class SkillLevelingHandlersTests
{
    private const int OldValue = 10;
    private const int NewValue = 13;
    private const int Delta = NewValue - OldValue;

    public static TheoryData<SkillLevelingHandler, CharacterStat[], CharacterResource[]> HandlersWithEffects => new TheoryData<SkillLevelingHandler, CharacterStat[], CharacterResource[]>
    {
        { new RedMagicSkillLevelingHandler(), new[] { CharacterStat.RedSpellpower }, new[] { CharacterResource.RedMana } },
        { new BlueMagicSkillLevelingHandler(), new[] { CharacterStat.BlueSpellpower }, new[] { CharacterResource.BlueMana } },
        { new GreenMagicSkillLevelingHandler(), new[] { CharacterStat.GreenSpellpower }, new[] { CharacterResource.GreenMana } },
        { new BlackMagicSkillLevelingHandler(), new[] { CharacterStat.BlackSpellpower }, new[] { CharacterResource.BlackMana } },
        { new CraftingSkillLevelingHandler(), new[] { CharacterStat.CraftingPower, CharacterStat.RepairPower }, Array.Empty<CharacterResource>() },
        { new EvasionSkillLevelingHandler(), new[] { CharacterStat.Dodge, CharacterStat.TrapAvoiding }, Array.Empty<CharacterResource>() },
        { new LegerdemainSkillLevelingHandler(), new[] { CharacterStat.Lockpicking, CharacterStat.Stealing, CharacterStat.Stealth, CharacterStat.TrapDisarming }, Array.Empty<CharacterResource>() },
        { new PersuasionSkillLevelingHandler(), new[] { CharacterStat.Bartering }, Array.Empty<CharacterResource>() },
        { new SneakingSkillLevelingHandler(), new[] { CharacterStat.Stealth, CharacterStat.StealthDetection, CharacterStat.BackstabPower, CharacterStat.TrapDetection, CharacterStat.Stealing }, Array.Empty<CharacterResource>() },
        { new ThrowingSkillLevelingHandler(), new[] { CharacterStat.ThrowingPower, CharacterStat.ThrowingPrecision }, Array.Empty<CharacterResource>() },
    };

    public static TheoryData<SkillLevelingHandler> HandlersWithoutEffects => new TheoryData<SkillLevelingHandler>
    {
        new AxesSkillLevelingHandler(),
        new BluntWeaponsSkillLevelingHandler(),
        new BowsSkillLevelingHandler(),
        new CrossbowsSkillLevelingHandler(),
        new DaggersSkillLevelingHandler(),
        new DualWeaponsSkillLevelingHandler(),
        new HeavyArmorSkillLevelingHandler(),
        new LightArmorSkillLevelingHandler(),
        new ShieldsSkillLevelingHandler(),
        new SwordsSkillLevelingHandler(),
        new UnarmedCombatSkillLevelingHandler(),
    };

    [Theory]
    [MemberData(nameof(HandlersWithEffects))]
    public void OnSkillLevelChanged_AltersItsStatsAndResourcesByTheLevelDelta(SkillLevelingHandler handler, CharacterStat[] stats, CharacterResource[] resources)
    {
        TestCreature character = new TestCreature();
        EventBag eventBag = new EventBag();
        CharacterSnapshot before = new CharacterSnapshot(character);

        handler.OnSkillLevelChanged(OldValue, NewValue, character, eventBag);

        CharacterSnapshot after = new CharacterSnapshot(character);
        Assert.Equal(stats.ToDictionary(x => x, x => (float)Delta), before.GetStatDifferences(after));
        Assert.Equal(resources.ToDictionary(x => x, x => Delta), before.GetResourceMaxValueDifferences(after));
        Assert.Equal(stats.Length + resources.Length, eventBag.Events.Count);
    }

    [Theory]
    [MemberData(nameof(HandlersWithoutEffects))]
    public void OnSkillLevelChanged_HandlerWithoutEffects_ChangesNothing(SkillLevelingHandler handler)
    {
        TestCreature character = new TestCreature();
        EventBag eventBag = new EventBag();
        CharacterSnapshot before = new CharacterSnapshot(character);

        handler.OnSkillLevelChanged(OldValue, NewValue, character, eventBag);

        CharacterSnapshot after = new CharacterSnapshot(character);
        Assert.Empty(before.GetStatDifferences(after));
        Assert.Empty(before.GetResourceMaxValueDifferences(after));
        Assert.Empty(eventBag.Events);
    }

    [Fact]
    public void OnSkillLevelChanged_Perception_AltersTheVisionRangeByOnePercentOfItsBasePerLevel()
    {
        TestCreature character = new TestCreature();
        EventBag eventBag = new EventBag();
        CharacterSnapshot before = new CharacterSnapshot(character);

        new PerceptionSkillLevelingHandler().OnSkillLevelChanged(OldValue, NewValue, character, eventBag);

        Dictionary<CharacterStat, float> differences = before.GetStatDifferences(new CharacterSnapshot(character));
        Assert.Equal(3, differences.Count);
        Assert.Equal(Delta, differences[CharacterStat.StealthDetection]);
        Assert.Equal(Delta, differences[CharacterStat.TrapDetection]);
        Assert.Equal(Delta * 0.06f, differences[CharacterStat.VisionRange], 0.001f);
        Assert.Equal(3, eventBag.Events.Count);
    }

    [Fact]
    public void OnSkillLevelChanged_NegativeDelta_DecreasesTheSameValues()
    {
        TestCreature character = new TestCreature();

        new PersuasionSkillLevelingHandler().OnSkillLevelChanged(8, 5, character, new EventBag());

        Assert.Equal(-3, character.GetStat(CharacterStat.Bartering));
    }
}
