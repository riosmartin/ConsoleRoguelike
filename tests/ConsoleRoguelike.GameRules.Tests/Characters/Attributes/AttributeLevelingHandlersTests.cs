using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;

namespace ConsoleRoguelike.GameRules.Tests.Characters.Attributes;

public class AttributeLevelingHandlersTests
{
    private const int OldValue = 2;
    private const int NewValue = 6;
    private const int Delta = NewValue - OldValue;

    private static void AssertLevelingChanges(AttributeLevelingHandler handler,
                                              Dictionary<CharacterStat, float> expectedStats,
                                              Dictionary<CharacterResource, int> expectedResourceMaxValues)
    {
        TestCreature character = new TestCreature();
        EventBag eventBag = new EventBag();
        CharacterSnapshot before = new CharacterSnapshot(character);

        handler.OnAttributeLevelChanged(OldValue, NewValue, character, eventBag);

        CharacterSnapshot after = new CharacterSnapshot(character);
        Assert.Equal(expectedStats, before.GetStatDifferences(after));
        Assert.Equal(expectedResourceMaxValues, before.GetResourceMaxValueDifferences(after));
        Assert.Equal(expectedStats.Count + expectedResourceMaxValues.Count, eventBag.Events.Count);
    }

    [Fact]
    public void Strength_IncreasesThrowingPowerAndCarryingCapacity()
    {
        AssertLevelingChanges(new StrengthLevelingHandler(),
                              new Dictionary<CharacterStat, float> { { CharacterStat.ThrowingPower, Delta }, { CharacterStat.CarryingCapacity, Delta } },
                              new Dictionary<CharacterResource, int>());
    }

    [Fact]
    public void Dexterity_IncreasesHitAndThrowingPrecision()
    {
        AssertLevelingChanges(new DexterityLevelingHandler(),
                              new Dictionary<CharacterStat, float> { { CharacterStat.MeleeHit, Delta }, { CharacterStat.RangedHit, Delta }, { CharacterStat.ThrowingPrecision, Delta } },
                              new Dictionary<CharacterResource, int>());
    }

    [Fact]
    public void Agility_IncreasesMaxSpDodgeAndTrapAvoiding()
    {
        AssertLevelingChanges(new AgilityLevelingHandler(),
                              new Dictionary<CharacterStat, float> { { CharacterStat.Dodge, Delta }, { CharacterStat.TrapAvoiding, Delta } },
                              new Dictionary<CharacterResource, int> { { CharacterResource.Sp, Delta } });
    }

    [Fact]
    public void Vitality_IncreasesMaxHpAndAQuarterOfEachAilmentResistance()
    {
        AssertLevelingChanges(new VitalityLevelingHandler(),
                              new Dictionary<CharacterStat, float>
                              {
                                  { CharacterStat.PoisonResistance, Delta / 4f },
                                  { CharacterStat.DiseaseResistance, Delta / 4f },
                                  { CharacterStat.BleedingResistance, Delta / 4f },
                              },
                              new Dictionary<CharacterResource, int> { { CharacterResource.Hp, Delta } });
    }

    [Fact]
    public void Intelligence_IncreasesLearningAndDetection()
    {
        AssertLevelingChanges(new IntelligenceLevelingHandler(),
                              new Dictionary<CharacterStat, float> { { CharacterStat.SkillLearning, Delta }, { CharacterStat.StealthDetection, Delta }, { CharacterStat.TrapDetection, Delta } },
                              new Dictionary<CharacterResource, int>());
    }

    [Fact]
    public void Handler_NegativeDelta_DecreasesTheSameValues()
    {
        TestCreature character = new TestCreature();

        new StrengthLevelingHandler().OnAttributeLevelChanged(5, 2, character, new EventBag());

        Assert.Equal(-3, character.GetStat(CharacterStat.ThrowingPower));
        Assert.Equal(-3, character.GetStat(CharacterStat.CarryingCapacity));
    }
}
