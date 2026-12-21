namespace ConsoleRoguelike.GameRules.Tests.Characters;

public class BaseCharacterTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Constructor_InitializesIdentityAndDefaults()
    {
        Conversation conversation = new Conversation(new ConversationPage(new List<ConversationChoice>()));

        TestHumanoid character = new TestHumanoid("Bob", 80, conversation);

        Assert.NotEqual(Guid.Empty, character.Id);
        Assert.Equal("Bob", character.Name);
        Assert.Same(conversation, character.Conversation);
        Assert.Equal(TurnState.WaitingForTurn, character.TurnState);
        Assert.False(character.BlocksVision);
        Assert.True(character.AllowsItemBeneath);
    }

    [Theory]
    [InlineData(CharacterResource.Hp, 80, 80)]
    [InlineData(CharacterResource.Food, 100, 100)]
    [InlineData(CharacterResource.RedMana, 0, 0)]
    [InlineData(CharacterResource.BlueMana, 0, 0)]
    [InlineData(CharacterResource.GreenMana, 0, 0)]
    [InlineData(CharacterResource.BlackMana, 0, 0)]
    public void Constructor_InitializesResources(CharacterResource resource, int expectedCurrent, int expectedMax)
    {
        TestCreature character = new TestCreature(maxHp: 80);

        Assert.Equal(expectedCurrent, character.GetResourceCurrentValue(resource));
        Assert.Equal(expectedMax, character.GetResourceMaxValue(resource));
    }

    [Fact]
    public void Constructor_StartsAttributesSkillsAndStatsAtZeroExceptTheVisionRange()
    {
        TestCreature character = new TestCreature();

        Assert.All(Enum.GetValues<CharacterAttribute>(), x => Assert.Equal(0, character.GetAttribute(x)));
        Assert.All(Enum.GetValues<CharacterSkill>(), x => Assert.Equal(0, character.GetSkill(x)));
        Assert.All(Enum.GetValues<CharacterStat>().Where(x => x != CharacterStat.VisionRange && x != CharacterStat.BackstabPower && x is not (CharacterStat.RedManaRegeneration or CharacterStat.BlueManaRegeneration or CharacterStat.GreenManaRegeneration or CharacterStat.BlackManaRegeneration)), x => Assert.Equal(0, character.GetStat(x)));
        Assert.Equal(6, character.GetStat(CharacterStat.VisionRange));
        Assert.All(new[] { CharacterStat.RedManaRegeneration, CharacterStat.BlueManaRegeneration, CharacterStat.GreenManaRegeneration, CharacterStat.BlackManaRegeneration }, stat => Assert.Equal(100, character.GetStat(stat)));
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
        TestCreature character = new TestCreature();

        character.AlterAttribute(CharacterAttribute.Agility, 3, _eventBag);

        Assert.Equal(3, character.GetAttribute(CharacterAttribute.Agility));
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

        character.AlterBaseSkill(CharacterSkill.Trading, 0.5f, _eventBag);

        Assert.Equal(0.5f, character.GetBaseSkill(CharacterSkill.Trading));
        Assert.Equal(0, character.GetSkill(CharacterSkill.Trading));
        Assert.Equal(0, character.GetStat(CharacterStat.Bartering));
        CharacterSkillChangedEvent changed = Assert.IsType<CharacterSkillChangedEvent>(Assert.Single(_eventBag.Events));
        Assert.Equal(0.5f, changed.Delta);
    }

    [Fact]
    public void AlterBaseSkill_CrossingLevels_AppliesItsLevelingAndEmitsLevelChanged()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Trading, 0.5f, _eventBag);

        character.AlterBaseSkill(CharacterSkill.Trading, 2f, _eventBag);

        Assert.Equal(2, character.GetSkill(CharacterSkill.Trading));
        Assert.Equal(2, character.GetStat(CharacterStat.Bartering));
        CharacterBaseSkillLevelChangedEvent levelChanged = Assert.Single(_eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>());
        Assert.Equal(2, levelChanged.NewValue);
    }

    [Fact]
    public void AlterBaseSkill_AboveTheMaximum_IsClampedAndLevelsUpToTheClampedValue()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Trading, 99f, _eventBag);

        character.AlterBaseSkill(CharacterSkill.Trading, 10f, _eventBag);

        Assert.Equal(100f, character.GetBaseSkill(CharacterSkill.Trading));
        Assert.Equal(100, character.GetStat(CharacterStat.Bartering));
        Assert.Equal(100, _eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>().Last().NewValue);
    }

    [Fact]
    public void AlterBaseSkill_AlreadyAtTheMaximum_DoesNotLevelUp()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Trading, 100f, _eventBag);
        int levelEvents = _eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>().Count();

        character.AlterBaseSkill(CharacterSkill.Trading, 5f, _eventBag);

        Assert.Equal(levelEvents, _eventBag.Events.OfType<CharacterBaseSkillLevelChangedEvent>().Count());
        Assert.Equal(100, character.GetStat(CharacterStat.Bartering));
    }

    [Fact]
    public void AddSkillXp_CarriesProgressAcrossLevelsAndAppliesTheirBenefits()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.RedMagic, 0.5f, _eventBag);
        character.AlterBonusSkill(CharacterSkill.RedMagic, 10, _eventBag);
        EventBag events = new EventBag();

        character.AddSkillXp(CharacterSkill.RedMagic, 130, events);

        Assert.Equal(2, (int)character.GetBaseSkill(CharacterSkill.RedMagic));
        Assert.Equal(6, SkillExperience.CurrentXp(character.GetBaseSkill(CharacterSkill.RedMagic)));
        Assert.Equal(12, character.GetSkill(CharacterSkill.RedMagic));
        Assert.Equal(12, character.GetResourceMaxValue(CharacterResource.RedMana));
        Assert.Equal(0, character.GetBaseSkill(CharacterSkill.BlueMagic));
        Assert.Equal(2, Assert.Single(events.Events.OfType<CharacterBaseSkillLevelChangedEvent>()).NewValue);
        CharacterSkillXpChangedEvent xp = Assert.Single(events.Events.OfType<CharacterSkillXpChangedEvent>());
        Assert.Equal(130, xp.Delta);
        Assert.Equal(6, xp.NewValue);
    }

    [Fact]
    public void AddSkillXp_ExactThresholdAtEveryLevel_PreservesTheIntegerXp()
    {
        TestCreature character = new TestCreature();
        int previousCost = 0;

        for (int level = 0; level < 100; level++)
        {
            int required = SkillExperience.RequiredXp(level);
            Assert.True(required > previousCost);
            character.AddSkillXp(CharacterSkill.Swords, required - 1, new EventBag());
            Assert.Equal(level, character.GetSkill(CharacterSkill.Swords));
            Assert.Equal(required - 1, SkillExperience.CurrentXp(character.GetBaseSkill(CharacterSkill.Swords)));
            character.AddSkillXp(CharacterSkill.Swords, 1, new EventBag());
            Assert.Equal(level + 1, character.GetBaseSkill(CharacterSkill.Swords));
            previousCost = required;
        }
    }

    [Fact]
    public void AddSkillXp_AtMastery_DiscardsOverflowAndStopsEmittingEvents()
    {
        TestCreature character = new TestCreature();
        character.AlterBaseSkill(CharacterSkill.Swords, 99f, _eventBag);
        EventBag events = new EventBag();

        character.AddSkillXp(CharacterSkill.Swords, 2000, events);
        character.AddSkillXp(CharacterSkill.Swords, 16, events);
        character.AddSkillXp(CharacterSkill.Axes, 0, events);

        Assert.Equal(100f, character.GetBaseSkill(CharacterSkill.Swords));
        CharacterSkillXpChangedEvent xp = Assert.Single(events.Events.OfType<CharacterSkillXpChangedEvent>());
        Assert.Equal(966, xp.Delta);
        Assert.Equal(0, xp.NewValue);
        Assert.Throws<ArgumentOutOfRangeException>(() => character.AddSkillXp(CharacterSkill.Swords, -1, events));
    }

    [Theory]
    [InlineData(100, 0, 24, 16, 0)]
    [InlineData(100, 100, 6, 4, 16)]
    [InlineData(0, 0, 6, 4, 0)]
    public void ReceiveAttack_PlayerWithMixedArmor_GrantsXpForEachPieceAndEvasion(int accuracy, int dodge, int lightXp, int heavyXp, int evasionXp)
    {
        TestPlayer player = new TestPlayer();
        TestCreature attacker = new TestCreature();
        World world = new TestWorldBuilder().WithHero(player, new Point(1, 1)).WithInhabitant(attacker, new Point(2, 1)).Build();
        player.EquipItem(new TestArmor(BodyPart.Head), BodyPart.Head, _eventBag);
        player.EquipItem(new TestArmor(BodyPart.Hands), BodyPart.Hands, _eventBag);
        player.EquipItem(new TestArmor(BodyPart.Feet), BodyPart.Feet, _eventBag);
        player.EquipItem(new TestArmor(BodyPart.Chest, category: ItemCategory.ArmorHeavy), BodyPart.Chest, _eventBag);
        player.EquipItem(new TestArmor(BodyPart.Legs, category: ItemCategory.ArmorHeavy), BodyPart.Legs, _eventBag);
        player.AlterStat(CharacterStat.Dodge, dodge, _eventBag);

        player.ReceiveAttack(new Attack(attacker, AttackType.Melee, DamageType.Physical, 10, accuracy, 0, null), world, _eventBag);

        Assert.Equal(lightXp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.LightArmor)));
        Assert.Equal(heavyXp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.HeavyArmor)));
        Assert.Equal(evasionXp, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Athletics)));
        Assert.All(Enum.GetValues<CharacterSkill>(), skill => Assert.Equal(0, attacker.GetBaseSkill(skill)));
    }

    [Fact]
    public void ReceiveAttack_PlayerWithFullLightArmor_TrainsOnLethalPhysicalHit()
    {
        TestPlayer player = new TestPlayer(maxHp: 10);
        TestCreature attacker = new TestCreature();
        World world = new TestWorldBuilder().WithHero(player, new Point(1, 1)).WithInhabitant(attacker, new Point(2, 1)).Build();
        foreach (BodyPart part in new[] { BodyPart.Head, BodyPart.Hands, BodyPart.Feet, BodyPart.Chest, BodyPart.Legs })
            player.EquipItem(new TestArmor(part), part, _eventBag);

        player.ReceiveAttack(new Attack(attacker, AttackType.Melee, DamageType.Physical, 10, 100, 0, null), world, _eventBag);

        Assert.True(player.IsDead);
        Assert.Equal(40, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.LightArmor)));
        Assert.Equal(0, SkillExperience.CurrentXp(player.GetBaseSkill(CharacterSkill.Athletics)));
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
        // Behaviour confirmed as intended (docs/Architecture.md Â§9.2, #2).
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
    public void HasEnoughResources_ChecksEveryResource()
    {
        TestCreature character = new TestCreature();

        Assert.True(character.HasEnoughResources(new Dictionary<CharacterResource, int> { { CharacterResource.Food, 100 }, { CharacterResource.Hp, 100 } }));
        Assert.False(character.HasEnoughResources(new Dictionary<CharacterResource, int> { { CharacterResource.Hp, 101 } }));
        Assert.False(character.HasEnoughResources(new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 } }));
    }

    [Fact]
    public void PerformAction_PaysTheCostsAndPerformsTheAction()
    {
        TestCreature character = new TestCreature();
        character.AlterBonusSkill(CharacterSkill.GreenMagic, 3, _eventBag);
        character.AlterResourceCurrentValue(CharacterResource.GreenMana, 3, _eventBag);
        TestSelfTargetAbility ability = new TestSelfTargetAbility();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.PerformAction(new CastSelfTargetAbilityAction(ability), world, _eventBag);

        Assert.Equal(2, character.GetResourceCurrentValue(CharacterResource.GreenMana));
        Assert.Equal(new Character[] { character }, ability.Casters);
    }

    [Theory]
    [InlineData(true, TurnState.EndingTurn)]
    [InlineData(false, TurnState.PlayingTurn)]
    public void PerformAction_EndsTheTurnOnlyIfTheActionConsumesIt(bool consumesTurn, TurnState expectedState)
    {
        TestCreature character = new TestCreature();
        TestSelfTargetAbility ability = new TestSelfTargetAbility { ConsumesTurn = consumesTurn };
        ability.AbilityCosts.Clear();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();
        character.StartTurn(world, _eventBag);

        character.PerformAction(new CastSelfTargetAbilityAction(ability), world, _eventBag);

        Assert.Equal(expectedState, character.TurnState);
    }

    [Fact]
    public void PerformAction_PerformerKilledByItsActionConsumingTheTurn_DoesNotEndTheTurn()
    {
        TestCreature character = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).WithHero(new TestPlayer(), new Point(3, 3)).Build();
        character.StartTurn(world, _eventBag);

        character.PerformAction(new CastSelfTargetAbilityAction(new LethalAbility()), world, _eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(character));
        Assert.Equal(TurnState.PlayingTurn, character.TurnState);
    }

    [Fact]
    public void PerformAction_NotEnoughResources_ThrowsWithoutPerforming()
    {
        TestCreature character = new TestCreature();
        TestSelfTargetAbility ability = new TestSelfTargetAbility();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        Assert.Throws<Exception>(() => character.PerformAction(new CastSelfTargetAbilityAction(ability), world, _eventBag));
        Assert.Empty(ability.Casters);
    }

    [Fact]
    public void StartTurn_StartsPlaying()
    {
        TestCreature character = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();

        character.StartTurn(world, _eventBag);

        Assert.Equal(TurnState.PlayingTurn, character.TurnState);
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

    [Theory]
    [InlineData(100)]
    [InlineData(0)]
    public void EndTurn_NonPlayer_NeitherConsumesFoodNorStarves(int food)
    {
        TestCreature character = new TestCreature(maxHp: 10);
        character.AlterResourceCurrentValue(CharacterResource.Food, food - 100, _eventBag);
        World world = new TestWorldBuilder().WithInhabitant(character, new Point(1, 1)).Build();
        character.StartTurn(world, _eventBag);

        character.EndTurn(world, _eventBag);

        Assert.Equal(TurnState.WaitingForTurn, character.TurnState);
        Assert.Equal(10, character.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(food, character.GetResourceCurrentValue(CharacterResource.Food));
    }
}

