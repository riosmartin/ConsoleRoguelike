using ConsoleRoguelike.Demo.Items.Instances.Armor.Shields;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;

namespace ConsoleRoguelike.Demo.Tests.Items;

public class EquipmentIdentityTests
{
    [Fact]
    public void ArmorCatalog_HasThreeOfEveryClassInEverySlot()
    {
        var armor = DemoItems.ConcreteTypes()
            .Where(x => typeof(BaseHeavyArmor).IsAssignableFrom(x) || typeof(BaseLightArmor).IsAssignableFrom(x))
            .Select(x => (Equipment)DemoItems.Create(x)).ToList();
        Assert.Equal(60, armor.Count);
        foreach (BodyPart slot in new[] { BodyPart.Head, BodyPart.Chest, BodyPart.Hands, BodyPart.Legs, BodyPart.Feet })
        foreach (ItemCategory category in new[] { ItemCategory.ArmorHeavy, ItemCategory.ArmorMedium, ItemCategory.ArmorLight, ItemCategory.ArmorRobe })
            Assert.Equal(3, armor.Count(x => x.BodyParts.Contains(slot) && ((Item)x).Category == category));
    }

    [Fact]
    public void Material_ScalesBothPositiveAndNegativeModifiersAndEnchantments()
    {
        var sword = new Claymore(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Volcanite);
        Assert.Equal(-12.5f, sword.ScaledProfile.Accuracy);
        Assert.Equal(50f, sword.ScaledProfile.Penetration);
        sword.SetEnchantment(new ArcanistEnchantment());
        Assert.Equal(17.5f, Assert.IsType<DealDamageOnHitEffect>(Assert.Single(sword.OnHitEffects)).Damage);
    }

    [Fact]
    public void PrismaticStaff_GrantsHalfTheColorPowerToEverySchool()
    {
        Hero hero = TestCharacters.CreateHero();
        EventBag events = new();
        var staff = new PrismaticStaff(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Hardsteel);
        hero.EquipItem(staff, BodyPart.MainHand, events);
        Assert.Equal(25, hero.GetStat(CharacterStat.RedSpellpower));
        Assert.Equal(25, hero.GetStat(CharacterStat.BlueSpellpower));
        Assert.Equal(25, hero.GetStat(CharacterStat.GreenSpellpower));
        Assert.Equal(25, hero.GetStat(CharacterStat.BlackSpellpower));
        Assert.Equal(110, hero.GetStat(CharacterStat.BlueManaRegeneration));
        hero.UnequipItem(BodyPart.MainHand, events);
        Assert.Equal(0, hero.GetStat(CharacterStat.RedSpellpower));
    }

    [Fact]
    public void Mana_RegeneratesAtTheEffectiveRate()
    {
        Hero hero = TestCharacters.CreateHero();
        EventBag events = new();
        hero.AlterResourceMaxValue(CharacterResource.BlueMana, 20, events);
        hero.AlterResourceCurrentValue(CharacterResource.BlueMana, -20, events);
        hero.AlterStat(CharacterStat.ManaRegeneration, 50, events);
        hero.AlterStat(CharacterStat.BlueManaRegeneration, 50, events);
        hero.RegenerateMana(19, events);
        Assert.Equal(0, hero.GetResourceCurrentValue(CharacterResource.BlueMana));
        hero.RegenerateMana(1, events);
        Assert.Equal(1, hero.GetResourceCurrentValue(CharacterResource.BlueMana));
    }

    [Fact]
    public void BleedingStacks_RefreshDurationAndTickFourDamagePerStack()
    {
        Hero target = TestCharacters.CreateHero();
        Citizen attacker = TestCharacters.CreateCitizen();
        World world = new TestWorldBuilder().WithInhabitant(target, new Point(1, 1)).WithInhabitant(attacker, new Point(2, 1)).Build();
        EventBag events = new();
        Attack attack = new(attacker, AttackType.Melee, DamageType.Physical, 1, 100, 0, null)
            { Profile = new WeaponCombatProfile(Bleed: 100) };
        target.ReceiveAttack(attack, world, events);
        target.ReceiveAttack(attack, world, events);
        Assert.Equal(2, target.GetBuff<BleedingBuff>().Stacks);
        target.StartTurn(world, events);
        target.EndTurn(world, events);
        Assert.Equal(90, target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(2, target.GetBuff<BleedingBuff>().TurnsRemaining);
    }

    [Fact]
    public void ParryNegatesHitAndImprovesNextAttack()
    {
        Hero target = TestCharacters.CreateHero();
        Citizen attacker = TestCharacters.CreateCitizen();
        World world = new TestWorldBuilder().WithInhabitant(target, new Point(1, 1)).WithInhabitant(attacker, new Point(2, 1)).Build();
        EventBag events = new();
        target.AlterStat(CharacterStat.Parry, 100, events);
        var result = target.ReceiveAttack(new Attack(attacker, AttackType.Melee, DamageType.Physical, 20, 100, 0, null), world, events);
        Assert.Equal(AttackResultType.Parried, result.Type);
        Assert.Equal(100, target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.NotNull(target.GetBuff<ParryBuff>());
        var prediction = attacker.PredictAttack(new Attack(target, AttackType.Melee, DamageType.Physical, 20, 50, 0, null));
        Assert.Equal(65, prediction.HitChance);
        target.StartTurn(world, events);
        target.EndTurn(world, events);
        Assert.Null(target.GetBuff<ParryBuff>());
    }

    [Fact]
    public void Crossbow_ReloadCostsATurnAndDoesNotConsumeBolt()
    {
        Hero shooter = TestCharacters.CreateHero();
        Citizen target = TestCharacters.CreateCitizen();
        World world = new TestWorldBuilder().WithInhabitant(shooter, new Point(1, 1)).WithInhabitant(target, new Point(3, 1)).Build();
        EventBag events = new();
        var crossbow = new LightCrossbow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        shooter.EquipItem(crossbow, BodyPart.MainHand, events);
        shooter.AddItem(DemoItems.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Ammunition.Bolt)));
        shooter.AddItem(DemoItems.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Ammunition.Bolt)));
        var attack = new RangedAttackAction(new Point(3, 1), target);
        Assert.True(crossbow.IsLoaded);
        attack.Perform(shooter, world, events);
        Assert.False(crossbow.IsLoaded);
        Assert.False(CapturedStates.AssertRoundTrip(crossbow).IsLoaded);
        Assert.IsType<ReloadRequiredResult>(attack.Validate(shooter, world));
        ReloadAction reload = new();
        Assert.True(reload.ConsumesTurn);
        Assert.IsType<SuccessfulActionResult>(reload.Validate(shooter, world));
        int before = shooter.GetItems().Count;
        reload.Perform(shooter, world, events);
        Assert.True(crossbow.IsLoaded);
        Assert.Equal(before, shooter.GetItems().Count);
    }
    [Fact]
    public void LegacyEquippedSword_GainsItsIntrinsicModifiersAndScaledEnchantmentOnce()
    {
        Hero hero = TestCharacters.CreateHero();
        EventBag events = new();
        var sword = new ShortSword(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Steel);
        sword.CharacterMutators.Clear();
        sword.AddCharacterMutator(new StatMutator(CharacterStat.VisionRange, 1));
        // The old Scouting enchantment gave one point regardless of material.
        sword.SetEnchantment(new ScoutingEnchantment());
        sword.CharacterMutators.RemoveAt(1);
        hero.EquipItem(sword, BodyPart.MainHand, events);
        StateCapture capture = new();
        capture.AddEntity(hero);
        var states = capture.Entities.ToList();
        states.Single(x => x.Id == sword.Id).Values.Remove("equipmentProfileVersion");
        var restore = new StateRestore(new List<MapState>(), states);
        Hero upgraded = restore.GetEntity<Hero>(hero.Id);
        Assert.Equal(9, upgraded.GetStat(CharacterStat.Dodge));
        Assert.Equal(24, upgraded.GetStat(CharacterStat.Parry));
        Assert.Equal(7.5f, upgraded.GetStat(CharacterStat.VisionRange));
        Hero restoredAgain = CapturedStates.AssertRoundTrip(upgraded);
        Assert.Equal(upgraded.GetStat(CharacterStat.Parry), restoredAgain.GetStat(CharacterStat.Parry));
    }
    [Fact]
    public void NegativeDodge_IncreasesAccuracyAndPenetrationReducesProtection()
    {
        Hero target = TestCharacters.CreateHero();
        Citizen attacker = TestCharacters.CreateCitizen();
        EventBag events = new();
        target.AlterStat(CharacterStat.Dodge, -12, events);
        target.AlterStat(CharacterStat.PhysicalResistance, 100, events);
        Attack attack = new(attacker, AttackType.Melee, DamageType.Physical, 34, 65, 0, null)
            { Profile = new WeaponCombatProfile(Penetration: 30) };
        var prediction = target.PredictAttack(attack);
        Assert.Equal(77, prediction.HitChance);
        Assert.Equal(20, prediction.ExpectedDamage);
    }

    [Fact]
    public void ShieldPrediction_UsesBlockChanceAndAbsorption()
    {
        Hero target = TestCharacters.CreateHero();
        Citizen attacker = TestCharacters.CreateCitizen();
        EventBag events = new();
        var shield = new RoundShield(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        target.EquipItem(shield, BodyPart.OffHand, events);
        Attack attack = new(attacker, AttackType.Melee, DamageType.Physical, 100, 100, 0, null);
        var prediction = target.PredictAttack(attack);
        Assert.Equal(38.4, prediction.BlockChance, 3);
        Assert.Equal(43, prediction.BlockedDamage);
        Assert.Equal(57.6, prediction.HitChance, 3);
    }

    [Fact]
    public void Stun_SkipsExactlyOneTurn()
    {
        Hero target = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(target, new Point(1, 1)).Build();
        EventBag events = new();
        target.AddBuff(new StunBuff(1, false), events);
        target.StartTurn(world, events);
        Assert.Equal(TurnState.EndingTurn, target.TurnState);
        target.EndTurn(world, events);
        Assert.Null(target.GetBuff<StunBuff>());
        target.StartTurn(world, events);
        Assert.Equal(TurnState.PlayingTurn, target.TurnState);
    }
}