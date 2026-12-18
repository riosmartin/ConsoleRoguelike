using ConsoleRoguelike.Demo.Tests.Fixtures;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Tests.Content;

/// <summary>
/// Every kind of Demo content captured and restored (<see cref="Restorable"/>): restoring it and capturing it again gives the same state.
/// </summary>
public class DemoContentStateTests
{
    private readonly EventBag _eventBag = new EventBag();

    public static TheoryData<Type> CharacterTypes()
    {
        TheoryData<Type> data = new TheoryData<Type>();
        foreach (Type type in typeof(Hero).Assembly.GetTypes().Where(x => typeof(Character).IsAssignableFrom(x) && !x.IsAbstract).OrderBy(x => x.Name))
        {
            data.Add(type);
        }
        return data;
    }

    private static Character CreateCharacter(Type characterType)
    {
        if (characterType == typeof(Hero))
            return TestCharacters.CreateHero();

        return typeof(Humanoid).IsAssignableFrom(characterType)
            ? (Character)Activator.CreateInstance(characterType, Guid.NewGuid(), "Someone")
            : (Character)Activator.CreateInstance(characterType, Guid.NewGuid());
    }

    [Theory]
    [MemberData(nameof(DemoContentTests.DemoItemTypes), MemberType = typeof(DemoContentTests))]
    public void EveryItem_IsRestoredAsItWas(Type itemType)
    {
        Item item = DemoItems.Create(itemType, condition: 37, quality: 81);

        Item restored = CapturedStates.AssertRoundTrip(item);

        Assert.Equal(item.Value, restored.Value);
        Assert.Equal(37, restored.Condition.CurrentValue);
        Assert.Equal(81, restored.Quality.CurrentValue);
    }

    [Theory]
    [MemberData(nameof(DemoContentTests.ApplicableEnchantments), MemberType = typeof(DemoContentTests))]
    public void EnchantedEquipment_KeepsWhatTheEnchantmentChangedWithoutApplyingItAgain(Type equipmentType, Type enchantmentType)
    {
        BaseItem item = (BaseItem)DemoItems.Create(equipmentType);
        item.SetEnchantment((ItemEnchantment)Activator.CreateInstance(enchantmentType));

        BaseItem restored = CapturedStates.AssertRoundTrip(item);

        Assert.IsType(enchantmentType, restored.Enchantment);
        Assert.Equal(item.Rarity, restored.Rarity);
        Assert.Equal(item.Value, restored.Value);
        Assert.Equal(((Equipment)item).CharacterMutators.Count, ((Equipment)restored).CharacterMutators.Count);
    }

    [Fact]
    public void RangedWeapon_KeepsItsChangedDamageAndRange()
    {
        LongBow bow = (LongBow)DemoItems.Create(typeof(LongBow));
        bow.AlterRangedDamage(7, _eventBag);
        bow.AlterRange(2, _eventBag);
        LongBow restored = CapturedStates.AssertRoundTrip(bow);
        Hero hero = TestCharacters.CreateHero();
        Assert.Equal(bow.GetRangedDamage(hero), restored.GetRangedDamage(hero));
        Assert.Equal(bow.GetRange(hero), restored.GetRange(hero));
        Assert.Equal(bow.AmmoType, restored.AmmoType);
    }

    [Fact]
    public void Weapon_KeepsItsAddedMutatorsAndOnHitEffects()
    {
        LongSword sword = (LongSword)DemoItems.Create(typeof(LongSword));
        sword.AddCharacterMutator(new AttributeMutator(CharacterAttribute.Strength, 2));
        sword.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 5));
        sword.Mutators.Add(new ConsoleRoguelike.GameRules.Items.Mutators.ValueMutator(10));
        Hero hero = TestCharacters.CreateHero();

        LongSword restored = CapturedStates.AssertRoundTrip(sword);

        Assert.Equal(sword.GetMeleeDamage(hero), restored.GetMeleeDamage(hero));
        DealDamageOnHitEffect effect = Assert.IsType<DealDamageOnHitEffect>(Assert.Single(restored.OnHitEffects));
        Assert.Equal(5, effect.Damage);
        Assert.Equal(Material.Iron, restored.Material);
    }

    [Fact]
    public void UsableItems_KeepTheirRemainingCooldown()
    {
        //No Demo item has a cooldown yet, so the state of the test doubles is restored into another instance.
        StateResolver noEntities = new StateRestore(new List<MapState>(), new List<EntityState>());
        StateWriter onSelf = new StateWriter();
        StateWriter onTile = new StateWriter();
        new TestUsableOnSelfItem(3, 2).CaptureState(onSelf);
        new TestUsableOnTileItem(3, 3, 1).CaptureState(onTile);
        TestUsableOnSelfItem restoredOnSelf = new TestUsableOnSelfItem(3, 0);
        TestUsableOnTileItem restoredOnTile = new TestUsableOnTileItem(3, 3, 0);

        restoredOnSelf.RestoreState(new StateReader(restoredOnSelf.Id, onSelf.Values, noEntities));
        restoredOnTile.RestoreState(new StateReader(restoredOnTile.Id, onTile.Values, noEntities));

        Assert.Equal(2, restoredOnSelf.RemainingCooldown);
        Assert.Equal(1, restoredOnTile.RemainingCooldown);
    }

    [Theory]
    [MemberData(nameof(CharacterTypes))]
    public void EveryCharacter_IsRestoredAsItWas(Type characterType)
    {
        Character character = CreateCharacter(characterType);
        Character attacker = TestCharacters.CreateCitizen("Attacker");
        character.AlterResourceCurrentValue(CharacterResource.Hp, -7, _eventBag);
        character.AlterAttribute(CharacterAttribute.Agility, 3, _eventBag);
        character.AlterBaseSkill(CharacterSkill.Swords, 12.5f, _eventBag);
        character.AddFaction(CharacterFaction.Hunter);
        character.AddEnemyFaction(CharacterFaction.Prey);
        character.AddBuff(new Buff(), _eventBag);
        character.BecomeHostileTo(attacker, _eventBag);

        Character restored = CapturedStates.AssertRoundTrip(character);

        Assert.Equal(character.Name, restored.Name);
        Assert.Equal(character.GetResourceCurrentValue(CharacterResource.Hp), restored.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(character.GetAttribute(CharacterAttribute.Agility), restored.GetAttribute(CharacterAttribute.Agility));
        Assert.Equal(character.GetStat(CharacterStat.Dodge), restored.GetStat(CharacterStat.Dodge));
        Assert.Equal(character.GetSkill(CharacterSkill.Swords), restored.GetSkill(CharacterSkill.Swords));
        Assert.True(restored.HasEnemyFaction(CharacterFaction.Prey));
        Assert.True(restored.HasBuff(typeof(Buff)));
    }

    [Fact]
    public void Humanoid_KeepsItsGoldInventoryAndEquipmentWithoutApplyingTheEquipmentAgain()
    {
        Hero hero = TestCharacters.CreateHero();
        LongSword sword = (LongSword)DemoItems.Create(typeof(LongSword));
        sword.AddCharacterMutator(new AttributeMutator(CharacterAttribute.Strength, 4));
        Item apple = DemoItems.Create(typeof(Apple));
        hero.AddItem(sword);
        hero.AddItem(apple);
        hero.EquipItem(sword, BodyPart.MainHand, _eventBag);
        hero.AlterGold(123, _eventBag);
        int strength = hero.GetAttribute(CharacterAttribute.Strength);

        Hero restored = CapturedStates.AssertRoundTrip(hero);

        Assert.Equal(strength, restored.GetAttribute(CharacterAttribute.Strength));
        Assert.Equal(hero.Gold, restored.Gold);
        Assert.Equal(sword.Id, restored.GetEquipment(BodyPart.MainHand).Id);
        Assert.Same(restored.GetEquipment(BodyPart.MainHand), restored.GetItems().Single(x => x.Id == sword.Id));
        Assert.Contains(restored.GetItems(), x => x.Id == apple.Id);
        Assert.Equal(hero.GetMeleeAttacks(hero).Single().Damage, restored.GetMeleeAttacks(restored).Single().Damage);
    }

    [Fact]
    public void Player_RestoresSkillProgressAndDiscoveryHistory()
    {
        Hero hero = TestCharacters.CreateHero();
        Character citizen = TestCharacters.CreateCitizen();
        hero.DiscoverCharacter(citizen, _eventBag);
        hero.AddSkillXp(CharacterSkill.Swords, 85, _eventBag);

        Hero restored = CapturedStates.AssertRoundTrip(hero);
        EventBag events = new EventBag();
        Assert.False(restored.DiscoverCharacter(citizen, events));
        Assert.Empty(events.Events);
        Assert.Equal(16, SkillExperience.CurrentXp(restored.GetBaseSkill(CharacterSkill.Perception)));
        Assert.Equal(1, restored.GetSkill(CharacterSkill.Swords));
        Assert.Equal(5, SkillExperience.CurrentXp(restored.GetBaseSkill(CharacterSkill.Swords)));

        restored.DiscoverCharacter(TestCharacters.CreateCitizen(), events);
        Assert.Equal(32, SkillExperience.CurrentXp(restored.GetBaseSkill(CharacterSkill.Perception)));
    }

    [Fact]
    public void Player_RestoresOlderStateWithEmptyDiscoveryHistory()
    {
        Hero hero = TestCharacters.CreateHero();
        Character citizen = TestCharacters.CreateCitizen();
        hero.DiscoverCharacter(citizen, _eventBag);
        StateCapture capture = new StateCapture();
        capture.AddEntity(hero);
        capture.Entities.Single().Values.Remove("discoveredCharacters");
        StateRestore restore = new StateRestore(capture.Maps, capture.Entities);
        Hero restored = restore.GetEntity<Hero>(hero.Id);

        Assert.True(restored.DiscoverCharacter(citizen, new EventBag()));
        Assert.Equal(32, SkillExperience.CurrentXp(restored.GetBaseSkill(CharacterSkill.Perception)));
    }

    [Fact]
    public void Character_KeepsItsLastAttackerAndTheHostility()
    {
        Bandit bandit = new Bandit(Guid.NewGuid(), "Bad");
        Citizen victim = TestCharacters.CreateCitizen("Victim");
        World world = new TestWorldBuilder().WithInhabitant(bandit, new Point(1, 1)).WithInhabitant(victim, new Point(2, 1)).Build();
        victim.ReceiveAttack(new Attack(bandit, AttackType.Melee, DamageType.True, 1, 100, 0, null), world, _eventBag);

        Citizen restored = CapturedStates.AssertRoundTrip(victim);

        Assert.Equal(bandit.Id, restored.LastAttacker.Id);
        Assert.True(restored.IsHostileTo(restored.LastAttacker, world));
    }

    [Fact]
    public void DeadPlayer_StaysDeadWithItsItems()
    {
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithHero(hero).WithInhabitant(hero, new Point(1, 1)).Build();
        hero.AddItem(DemoItems.Create(typeof(Apple)));
        hero.AlterResourceCurrentValue(CharacterResource.Hp, -100, _eventBag);
        hero.Die(world, _eventBag);

        Hero restored = CapturedStates.AssertRoundTrip(hero);

        Assert.True(restored.IsDead);
        Assert.Single(restored.GetItems());
    }

    [Fact]
    public void SignpostAndHeadstone_AreRestored()
    {
        Signpost signpost = CapturedStates.AssertRoundTrip(new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory));
        Hero hero = TestCharacters.CreateHero();
        Headstone headstone = CapturedStates.AssertRoundTrip(new Headstone(Guid.NewGuid(), hero));

        Assert.Equal(SignpostMessage.RickardsArmory, signpost.Message);
        Assert.Equal(hero.Id, headstone.Player.Id);
    }
}
