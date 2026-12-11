namespace ConsoleRoguelike.GameRules.Tests.Characters;

public class BaseCharacterTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Constructor_InitializesIdentityAndDefaults()
    {
        Conversation conversation = new Conversation(new ConversationPage(new List<ConversationChoice>()));

        TestHumanoid character = new TestHumanoid("Bob", 80, 60, conversation);

        Assert.NotEqual(Guid.Empty, character.Id);
        Assert.Equal("Bob", character.Name);
        Assert.Same(conversation, character.Conversation);
        Assert.Equal(TurnState.WaitingForTurn, character.TurnState);
        Assert.False(character.BlocksVision);
        Assert.True(character.AllowsItemBeneath);
    }

    [Theory]
    [InlineData(CharacterResource.Hp, 80, 80)]
    [InlineData(CharacterResource.Sp, 60, 60)]
    [InlineData(CharacterResource.Food, 100, 100)]
    [InlineData(CharacterResource.RedMana, 0, 0)]
    [InlineData(CharacterResource.BlueMana, 0, 0)]
    [InlineData(CharacterResource.GreenMana, 0, 0)]
    [InlineData(CharacterResource.BlackMana, 0, 0)]
    public void Constructor_InitializesResources(CharacterResource resource, int expectedCurrent, int expectedMax)
    {
        TestCreature character = new TestCreature(maxHp: 80, maxSp: 60);

        Assert.Equal(expectedCurrent, character.GetResourceCurrentValue(resource));
        Assert.Equal(expectedMax, character.GetResourceMaxValue(resource));
    }

    [Fact]
    public void Constructor_StartsAttributesSkillsAndStatsAtZeroExceptTheVisionRange()
    {
        TestCreature character = new TestCreature();

        Assert.All(Enum.GetValues<CharacterAttribute>(), x => Assert.Equal(0, character.GetAttribute(x)));
        Assert.All(Enum.GetValues<CharacterSkill>(), x => Assert.Equal(0, character.GetSkill(x)));
        Assert.All(Enum.GetValues<CharacterStat>().Where(x => x != CharacterStat.VisionRange), x => Assert.Equal(0, character.GetStat(x)));
        Assert.Equal(6, character.GetStat(CharacterStat.VisionRange));
    }

    [Theory]
    [InlineData(0, 6)]
    [InlineData(2, 8)]
    [InlineData(0.9f, 6)]
    [InlineData(-4, 2)]
    [InlineData(-6, 1)]
    [InlineData(-50, 1)]
    public void VisionRange_IsTheStatRoundedDownAndNeverBelowOne(float delta, int expected)
    {
        TestCreature character = new TestCreature();

        character.AlterStat(CharacterStat.VisionRange, delta, _eventBag);

        Assert.Equal(expected, character.VisionRange);
    }

    [Fact]
    public void VisionRange_EachPerceptionLevelAddsOnePercentOfTheBaseRange()
    {
        TestCreature character = new TestCreature();

        for (int i = 0; i < 50; i++)
        {
            character.AlterBaseSkill(CharacterSkill.Perception, 1, _eventBag);
        }
        Assert.Equal(9, character.VisionRange);

        for (int i = 0; i < 50; i++)
        {
            character.AlterBaseSkill(CharacterSkill.Perception, 1, _eventBag);
        }
        Assert.Equal(12, character.VisionRange);
    }

    [Fact]
    public void Creature_HasNoResistancesNorConversation()
    {
        TestCreature creature = new TestCreature();

        Assert.All(Enum.GetValues<Resistance>(), x => Assert.Equal(0, creature.GetResistance(x)));
        Assert.Null(creature.Conversation);
    }

    [Fact]
    public void AddBuff_StoresTheBuffByType()
    {
        TestCreature character = new TestCreature();

        character.AddBuff(new TestBuff(), _eventBag);

        Assert.True(character.HasBuff(typeof(TestBuff)));
        Assert.False(character.HasBuff(typeof(OtherTestBuff)));
    }

    [Fact]
    public void AddBuff_SameTypeTwice_Throws()
    {
        TestCreature character = new TestCreature();
        character.AddBuff(new TestBuff(), _eventBag);

        Assert.Throws<Exception>(() => character.AddBuff(new TestBuff(), _eventBag));
    }

    [Fact]
    public void RemoveBuff_RemovesTheBuffOfThatType()
    {
        TestCreature character = new TestCreature();
        character.AddBuff(new TestBuff(), _eventBag);
        character.AddBuff(new OtherTestBuff(), _eventBag);

        character.RemoveBuff(new TestBuff(), _eventBag);

        Assert.False(character.HasBuff(typeof(TestBuff)));
        Assert.True(character.HasBuff(typeof(OtherTestBuff)));
    }

    [Fact]
    public void ReplaceBuff_AddsOrReplacesTheBuffOfThatType()
    {
        TestCreature character = new TestCreature();

        character.ReplaceBuff(new TestBuff(), _eventBag);
        character.ReplaceBuff(new TestBuff(), _eventBag);

        Assert.True(character.HasBuff(typeof(TestBuff)));
    }

    [Fact]
    public void AlterResourceCurrentValue_ChangesValueAndEmitsEvent()
    {
        TestCreature character = new TestCreature(maxHp: 100);

        character.AlterResourceCurrentValue(CharacterResource.Hp, -30, _eventBag);

        Assert.Equal(70, character.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.False(character.IsResourceFull(CharacterResource.Hp));
        CharacterResourceCurrentValueChangedEvent changed = Assert.IsType<CharacterResourceCurrentValueChangedEvent>(Assert.Single(_eventBag.Events));
        Assert.Equal(CharacterResource.Hp, changed.Attribute);
        Assert.Equal(-30, changed.Delta);
    }

    [Fact]
    public void AlterResourceCurrentValue_IsClampedToTheMax()
    {
        TestCreature character = new TestCreature(maxHp: 100);

        character.AlterResourceCurrentValue(CharacterResource.Hp, 50, _eventBag);

        Assert.Equal(100, character.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.True(character.IsResourceFull(CharacterResource.Hp));
    }

    [Fact]
    public void AlterResourceCurrentValue_SpCanGoNegative()
    {
        TestCreature character = new TestCreature(maxSp: 20);

        character.AlterResourceCurrentValue(CharacterResource.Sp, -50, _eventBag);

        Assert.Equal(-30, character.GetResourceCurrentValue(CharacterResource.Sp));
    }

    [Fact]
    public void AlterResourceMaxValue_ChangesMaxAndEmitsEvent()
    {
        TestCreature character = new TestCreature();

        character.AlterResourceMaxValue(CharacterResource.RedMana, 5, _eventBag);

        Assert.Equal(5, character.GetResourceMaxValue(CharacterResource.RedMana));
        CharacterResourceMaxValueChangedEvent changed = Assert.IsType<CharacterResourceMaxValueChangedEvent>(Assert.Single(_eventBag.Events));
        Assert.Equal(5, changed.Delta);
    }

    [Fact]
    public void AlterAttribute_ChangesTheAttributeAppliesItsLevelingAndEmitsEvent()
    {
        TestCreature character = new TestCreature(maxSp: 100);

        character.AlterAttribute(CharacterAttribute.Agility, 3, _eventBag);

        Assert.Equal(3, character.GetAttribute(CharacterAttribute.Agility));
        Assert.Equal(103, character.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Equal(3, character.GetStat(CharacterStat.Dodge));
        CharacterAttributeChangedEvent changed = Assert.IsType<CharacterAttributeChangedEvent>(_eventBag.Events.Last());
        Assert.Equal(CharacterAttribute.Agility, changed.Attribute);
        Assert.Equal(3, changed.Delta);
    }

    [Fact]
    public void AlterBaseSkill_ZeroDelta_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new TestCreature().AlterBaseSkill(CharacterSkill.Swords, 0, _eventBag));
    }

    [Fact]
    public void AlterBaseSkill_WithinTheSameLevel_OnlyEmitsSkillChanged()
    {
        TestCreature character = new TestCreature();

        character.AlterBaseSkill(CharacterSkill.Persuasion, 0.5f, _eventBag);

        Assert.Equal(0.5f, character.GetBaseSkill(CharacterSkill.Persuasion));
        Assert.Equal(0, character.GetSkill(CharacterSkill.Persuasion));
        Assert.Equal(0, character.GetStat(CharacterStat.Bartering));
        CharacterSkillChangedEvent changed = Assert.IsType<CharacterSkillChangedEvent>(Assert.Single(_eventBag.Events));
        Assert.Equal(0.5f, changed.Delta);
    }

    [Fact]
    public void AlterBaseSkill_CrossingLevels_AppliesItsLevelingAndEmitsLevelChanged()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Persuasion, 0.5f, _eventBag);

        character.AlterBaseSkill(CharacterSkill.Persuasion, 2f, _eventBag);

        Assert.Equal(2, character.GetSkill(CharacterSkill.Persuasion));
        Assert.Equal(2, character.GetStat(CharacterStat.Bartering));
        CharacterBaseSkillLevelChangedEvent levelChanged = Assert.Single(_eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>());
        Assert.Equal(2, levelChanged.NewValue);
    }

    [Fact]
    public void AlterBaseSkill_AboveTheMaximum_IsClampedAndLevelsUpToTheClampedValue()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Persuasion, 99f, _eventBag);

        character.AlterBaseSkill(CharacterSkill.Persuasion, 10f, _eventBag);

        Assert.Equal(100f, character.GetBaseSkill(CharacterSkill.Persuasion));
        Assert.Equal(100, character.GetStat(CharacterStat.Bartering));
        Assert.Equal(100, _eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>().Last().NewValue);
    }

    [Fact]
    public void AlterBaseSkill_AlreadyAtTheMaximum_DoesNotLevelUp()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Persuasion, 100f, _eventBag);
        int levelEvents = _eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>().Count();

        character.AlterBaseSkill(CharacterSkill.Persuasion, 5f, _eventBag);

        Assert.Equal(levelEvents, _eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>().Count());
        Assert.Equal(100, character.GetStat(CharacterStat.Bartering));
    }

    [Fact]
    public void AlterBonusSkill_AddsToTheSkillAppliesItsLevelingAndEmitsEvent()
    {
        TestCreature character = new TestCreature();

        character.AlterBonusSkill(CharacterSkill.RedMagic, 4, _eventBag);

        Assert.Equal(4, character.GetBonusSkill(CharacterSkill.RedMagic));
        Assert.Equal(4, character.GetSkill(CharacterSkill.RedMagic));
        Assert.Equal(4, character.GetResourceMaxValue(CharacterResource.RedMana));
        Assert.IsType<CharacterSkillChangedEvent>(_eventBag.Events.Last());
    }

    [Theory]
    [InlineData(2.9f, 1, 3)]
    [InlineData(2.5f, 0, 2)]
    [InlineData(0.99f, 0, 0)]
    public void GetSkill_AddsBaseAndBonusRoundingTowardsZero(float baseSkill, int bonusSkill, int expected)
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Daggers, baseSkill, _eventBag);
        if (bonusSkill != 0)
            character.AlterBonusSkill(CharacterSkill.Daggers, bonusSkill, _eventBag);

        Assert.Equal(expected, character.GetSkill(CharacterSkill.Daggers));
    }

    [Fact]
    public void AlterStat_AddsDeltaAndEmitsEvent()
    {
        TestCreature character = new TestCreature();

        character.AlterStat(CharacterStat.MeleeHit, 2.5f, _eventBag);

        Assert.Equal(2.5f, character.GetStat(CharacterStat.MeleeHit));
        CharacterStatChangedEvent changed = Assert.IsType<CharacterStatChangedEvent>(Assert.Single(_eventBag.Events));
        Assert.Equal(CharacterStat.MeleeHit, changed.Stat);
    }

    [Fact]
    public void ReceiveHealing_HealsClampedToMaxHp()
    {
        TestCreature character = new TestCreature(maxHp: 100);
        character.AlterResourceCurrentValue(CharacterResource.Hp, -50, _eventBag);
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.ReceiveHealing(new Healing(80), world, _eventBag);

        Assert.Equal(100, character.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Theory]
    [InlineData(30, 30)]
    [InlineData(80, 20)]
    public void ReceiveHealing_ReportsMinimumOfAmountAndMaxHpMinusAmount(int amount, int expected)
    {
        // Behaviour confirmed as intended (docs/Architecture.md §9.2, #2).
        TestCreature character = new TestCreature(maxHp: 100);
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        HealingResult result = character.ReceiveHealing(new Healing(amount), world, _eventBag);

        Assert.Equal(expected, result.HealingApplied);
    }

    [Theory]
    [InlineData(DamageType.Physical, 50, 0, 0, 20)]
    [InlineData(DamageType.Magical, 0, 100, 0, 15)]
    [InlineData(DamageType.Phantasmal, 0, 0, 300, 7)]
    [InlineData(DamageType.True, 100, 100, 100, 30)]
    public void ReceiveAttack_ReducesDamageByTheMatchingResistance(DamageType damageType, int physical, int magical, int phantasmal, int expectedDamage)
    {
        TestHumanoid defender = new TestHumanoid(maxHp: 100);
        defender.AlterStat(CharacterStat.PhysicalResistance, physical, _eventBag);
        defender.AlterStat(CharacterStat.MagicalResistance, magical, _eventBag);
        defender.AlterStat(CharacterStat.PhantasmalResistance, phantasmal, _eventBag);
        World world = new TestWorldBuilder().WithInhabitant(defender, new Point(1, 1)).Build();

        AttackResult result = defender.ReceiveAttack(new Attack(new TestCreature(), AttackType.Melee, damageType, 30, 100, 0, null), world, _eventBag);

        Assert.Equal(AttackResultType.Hit, result.Type);
        Assert.Equal(expectedDamage, result.DamageDealt);
        Assert.Equal(100 - expectedDamage, defender.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void ReceiveAttack_UnknownDamageType_Throws()
    {
        TestCreature defender = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(defender, new Point(1, 1)).Build();

        Assert.Throws<Exception>(() => defender.ReceiveAttack(new Attack(new TestCreature(), AttackType.Melee, (DamageType)999, 5, 100, 0, null), world, _eventBag));
    }

    [Fact]
    public void ReceiveAttack_LethalDamage_KillsTheCharacter()
    {
        TestCreature defender = new TestCreature(maxHp: 10);
        TestCreature other = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(defender, new Point(1, 1)).WithInhabitant(other, new Point(2, 2)).Build();

        AttackResult result = defender.ReceiveAttack(new Attack(other, AttackType.Melee, DamageType.True, 25, 100, 0, null), world, _eventBag);

        Assert.Equal(25, result.DamageDealt);
        Assert.Equal(0, defender.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.False(defender.CanBeAttacked());
        Assert.False(world.CurrentMap.InhabitantExists(defender));
        Assert.Same(other, world.CurrentCharacter());
        Assert.Same(defender, Assert.IsType<CharacterDiedEvent>(_eventBag.Events.Last()).Character);
    }

    [Fact]
    public void ReceiveAttack_AlreadyDead_IsIgnored()
    {
        TestCreature defender = new TestCreature(maxHp: 10);
        World world = new TestWorldBuilder().WithInhabitant(defender, new Point(1, 1)).Build();
        defender.AlterResourceCurrentValue(CharacterResource.Hp, -10, _eventBag);

        AttackResult result = defender.ReceiveAttack(new Attack(new TestCreature(), AttackType.Melee, DamageType.True, 5, 100, 0, null), world, _eventBag);

        Assert.Equal(AttackResult.Ignored, result);
    }

    [Fact]
    public void CanBeAttacked_AliveCharacter_ReturnsTrue()
    {
        Assert.True(new TestCreature().CanBeAttacked());
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(9, false)]
    public void HasEnoughSkill_ComparesParentSkillWithTheAbilityMinimum(int skill, bool expected)
    {
        TestCreature character = new TestCreature();
        character.AlterBonusSkill(CharacterSkill.Swords, skill, _eventBag);

        Assert.Equal(expected, character.HasEnoughSkill(new TestAbility(CharacterSkill.Swords, 10)));
    }

    [Fact]
    public void HasEnoughResources_ChecksEveryResourceExceptSp()
    {
        TestCreature character = new TestCreature(maxSp: 10);

        Assert.True(character.HasEnoughResources(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 500 }, { CharacterResource.Hp, 100 } }));
        Assert.False(character.HasEnoughResources(new Dictionary<CharacterResource, int> { { CharacterResource.Hp, 101 } }));
        Assert.False(character.HasEnoughResources(new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 } }));
    }

    [Fact]
    public void PerformAction_PaysTheCostsAndPerformsTheAction()
    {
        TestCreature character = new TestCreature(maxSp: 100);
        character.AlterBonusSkill(CharacterSkill.GreenMagic, 3, _eventBag);
        character.AlterResourceCurrentValue(CharacterResource.GreenMana, 3, _eventBag);
        TestSelfTargetAbility ability = new TestSelfTargetAbility();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.PerformAction(new CastSelfTargetAbilityAction(ability), world, _eventBag);

        Assert.Equal(95, character.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Equal(2, character.GetResourceCurrentValue(CharacterResource.GreenMana));
        Assert.Equal(new Character[] { character }, ability.Casters);
    }

    [Fact]
    public void PerformAction_NotEnoughResources_ThrowsWithoutPerforming()
    {
        TestCreature character = new TestCreature();
        TestSelfTargetAbility ability = new TestSelfTargetAbility();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        Assert.Throws<Exception>(() => character.PerformAction(new CastSelfTargetAbilityAction(ability), world, _eventBag));
        Assert.Empty(ability.Casters);
        Assert.Equal(100, character.GetResourceCurrentValue(CharacterResource.Sp));
    }

    [Fact]
    public void StartTurn_RefillsSpAndStartsPlaying()
    {
        TestCreature character = new TestCreature(maxSp: 50);
        character.AlterResourceCurrentValue(CharacterResource.Sp, -70, _eventBag);
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.StartTurn(world, _eventBag);

        Assert.Equal(TurnState.PlayingTurn, character.TurnState);
        Assert.Equal(30, character.GetResourceCurrentValue(CharacterResource.Sp));
    }

    [Fact]
    public void Pass_EndsTheTurn()
    {
        TestCreature character = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();
        character.StartTurn(world, _eventBag);

        character.Pass(world, _eventBag);

        Assert.Equal(TurnState.EndingTurn, character.TurnState);
    }

    [Fact]
    public void EndTurn_OnARoundMultipleOfTen_ConsumesFoodAndWaits()
    {
        TestCreature character = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.EndTurn(world, _eventBag);

        Assert.Equal(TurnState.WaitingForTurn, character.TurnState);
        Assert.Equal(99, character.GetResourceCurrentValue(CharacterResource.Food));
    }

    [Fact]
    public void EndTurn_OnOtherRounds_DoesNotConsumeFood()
    {
        TestCreature character = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();
        world.AdvanceTurn();

        character.EndTurn(world, _eventBag);

        Assert.Equal(1, world.CurrentRound);
        Assert.Equal(100, character.GetResourceCurrentValue(CharacterResource.Food));
    }

    [Fact]
    public void EndTurn_Starving_LosesOneHp()
    {
        TestCreature character = new TestCreature(maxHp: 10);
        character.AlterResourceCurrentValue(CharacterResource.Food, -100, _eventBag);
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.EndTurn(world, _eventBag);

        Assert.Equal(9, character.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(0, character.GetResourceCurrentValue(CharacterResource.Food));
    }
}
