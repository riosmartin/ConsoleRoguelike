namespace ConsoleRoguelike.Demo.Tests.Items.Weapons;

public class BaseRangedWeaponTests
{
    private readonly EventBag _eventBag = new EventBag();

    private static LongBow CreateLongBow(Material material = Material.Iron, int condition = 0, int quality = 0)
    {
        return new LongBow(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), material);
    }

    private Hero CreateAttacker(float rangedHit = 0, float rangedCrit = 0, int bowsSkill = 0)
    {
        Hero attacker = TestCharacters.CreateHero();
        if (rangedHit != 0)
            attacker.AlterStat(CharacterStat.RangedHit, rangedHit, _eventBag);
        if (rangedCrit != 0)
            attacker.AlterStat(CharacterStat.RangedCrit, rangedCrit, _eventBag);
        if (bowsSkill != 0)
            attacker.AlterBonusSkill(CharacterSkill.Bows, bowsSkill, _eventBag);
        return attacker;
    }

    [Fact]
    public void WeaponFamilies_HaveThePlannedAverageDamage()
    {
        Hero hero = CreateAttacker();
        List<Item> weapons = DemoItems.ConcreteTypes().Where(x => typeof(MeleeWeapon).IsAssignableFrom(x) || typeof(RangedWeapon).IsAssignableFrom(x))
            .Select(x => DemoItems.Create(x, condition: 0, quality: 0)).ToList();
        double melee = weapons.OfType<BaseMeleeWeapon>().Where(x => x.IsTwoHanded && x is not BaseStaff).Average(x => x.GetMeleeDamage(hero));
        double bows = weapons.OfType<BaseBow>().Average(x => x.GetRangedDamage(hero));
        double crossbows = weapons.OfType<BaseCrossbow>().Where(x => x.IsTwoHanded).Average(x => x.GetRangedDamage(hero));
        Assert.InRange(melee / bows, 1.7, 1.9);
        Assert.InRange(melee / (crossbows / 2), 1.8, 2.1);
    }

    [Theory]
    [InlineData(typeof(ShortBow), 40, 6)]
    [InlineData(typeof(RecurveBow), 43, 7)]
    [InlineData(typeof(LongBow), 46, 8)]
    [InlineData(typeof(CrabBow), 49, 9)]
    [InlineData(typeof(CompoundBow), 52, 10)]
    [InlineData(typeof(HandCrossbow), 36, 6)]
    [InlineData(typeof(LightCrossbow), 74, 8)]
    [InlineData(typeof(LeverCrossbow), 82, 8)]
    [InlineData(typeof(WindlassCrossbow), 90, 9)]
    [InlineData(typeof(Arbalest), 98, 10)]
    public void Weapon_HasItsPlannedDamageAndRange(Type type, int damage, int range)
    {
        BaseRangedWeapon weapon = (BaseRangedWeapon)DemoItems.Create(type, condition: 0, quality: 0);
        Hero hero = CreateAttacker();
        Assert.Equal(damage, weapon.GetRangedDamage(hero));
        Assert.Equal(range, weapon.GetRange(hero));
        Assert.Equal(new[] { BodyPart.MainHand }, weapon.BodyParts);
    }

    [Fact]
    public void Bow_SetsCategoryCombatSkillAndBodyParts()
    {
        LongBow bow = CreateLongBow();

        Assert.Equal(ItemCategory.WeaponBow, bow.Category);
        Assert.Equal(CharacterSkill.Bows, bow.CombatSkill);
        Assert.Equal(typeof(ConsoleRoguelike.Demo.Items.Instances.Ammunition.Arrow), bow.AmmoType);
        Assert.Equal(new[] { BodyPart.MainHand }, bow.BodyParts);
        Assert.Equal(Material.Iron, bow.Material);
        Assert.Empty(bow.OnHitEffects);
    }

    [Fact]
    public void Crossbow_SetsCategoryCombatSkillAndBodyParts()
    {
        HandCrossbow crossbow = new HandCrossbow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);

        Assert.Equal(ItemCategory.WeaponCrossbow, crossbow.Category);
        Assert.Equal(CharacterSkill.Crossbows, crossbow.CombatSkill);
        Assert.Equal(typeof(ConsoleRoguelike.Demo.Items.Instances.Ammunition.Bolt), crossbow.AmmoType);
        Assert.Equal(new[] { BodyPart.MainHand }, crossbow.BodyParts);
    }

    [Fact]
    public void Bow_DamageAndRangeAreNotSwapped()
    {
        LongBow bow = CreateLongBow();
        Hero attacker = CreateAttacker();

        Assert.Equal(46, bow.GetRangedDamage(attacker));
        Assert.Equal(8, bow.GetRange(attacker));
    }

    [Fact]
    public void Crossbow_ConsumesOnlyABoltAndUsesTheProjectileTrajectory()
    {
        Hero shooter = TestCharacters.CreateHero();
        Citizen blocker = TestCharacters.CreateCitizen("Blocker");
        Citizen target = TestCharacters.CreateCitizen("Target");
        Point destination = new Point(5, 1);
        World world = new TestWorldBuilder().WithInhabitant(shooter, new Point(1, 1))
            .WithInhabitant(blocker, new Point(3, 1)).WithInhabitant(target, destination).Build();
        EventBag events = new EventBag();
        shooter.EquipItem(new LightCrossbow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.MainHand, events);
        shooter.AddItem(new ConsoleRoguelike.Demo.Items.Instances.Ammunition.Bolt(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        shooter.AddItem(new ConsoleRoguelike.Demo.Items.Instances.Ammunition.Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        RangedAttackAction shot = new RangedAttackAction(destination, target);
        Assert.IsType<SuccessfulActionResult>(shot.Validate(shooter, world));

        shot.Perform(shooter, world, events);

        Assert.Empty(shooter.GetItems().OfType<ConsoleRoguelike.Demo.Items.Instances.Ammunition.Bolt>());
        Assert.Single(shooter.GetItems().OfType<ConsoleRoguelike.Demo.Items.Instances.Ammunition.Arrow>());
        Assert.Equal(new[] { new Point(2, 1), new Point(3, 1) }, Assert.Single(events.Events.OfType<RangedProjectileEvent>()).Path);
        Assert.Same(blocker, Assert.Single(events.Events.OfType<RangedAttackEvent>()).Target);
    }

    [Fact]
    public void Crossbow_DamageAndRangeAreNotSwapped()
    {
        HandCrossbow crossbow = new HandCrossbow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        Hero attacker = CreateAttacker();

        Assert.Equal(36, crossbow.GetRangedDamage(attacker));
        Assert.Equal(6, crossbow.GetRange(attacker));
    }

    [Theory]
    [InlineData(Material.Bronze, 0, 0, 34)]
    [InlineData(Material.Iron, 0, 0, 46)]
    [InlineData(Material.Steel, 0, 0, 69)]
    [InlineData(Material.Iron, 100, 100, 92)]
    public void GetRangedDamage_AdjustsBaseDamageByConditionQualityAndMaterial(Material material, int condition, int quality, int expected)
    {
        Assert.Equal(expected, CreateLongBow(material, condition, quality).GetRangedDamage(CreateAttacker()));
    }

    [Fact]
    public void GetHitChance_AddsRangedHitAndCombatSkill()
    {
        Assert.Equal(100, CreateLongBow().GetHitChance(CreateAttacker(rangedHit: 10, bowsSkill: 20)));
        Assert.Equal(88, CreateLongBow().GetHitChance(CreateAttacker(rangedHit: 10, bowsSkill: 20), 6));
        Assert.Equal(58, CreateLongBow().GetHitChance(CreateAttacker(), 6));
    }

    [Fact]
    public void GetCritChance_AddsRangedCritAndAQuarterOfTheCombatSkill()
    {
        Assert.Equal(15, CreateLongBow().GetCritChance(CreateAttacker(rangedCrit: 5, bowsSkill: 20)));
    }

    [Fact]
    public void GetRangedAttack_BuildsAPhysicalRangedAttackFromTheWeaponFormulas()
    {
        LongBow bow = CreateLongBow();
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 3);
        bow.AddOnHitEffect(onHitEffect, _eventBag);
        Hero attacker = CreateAttacker(rangedHit: 10, rangedCrit: 5, bowsSkill: 20);

        Attack attack = bow.GetRangedAttack(attacker, TestCharacters.CreateCitizen(), 4);

        Assert.Same(attacker, attack.Attacker);
        Assert.Equal(AttackType.Ranged, attack.AttackType);
        Assert.Equal(DamageType.Physical, attack.DamageType);
        Assert.Equal(46, attack.Damage);
        Assert.Equal(98, attack.HitChance);
        Assert.Equal(15, attack.CritChance);
        Assert.Equal(new OnHitEffect[] { onHitEffect }, attack.OnHitEffects);
        Assert.NotSame(bow.OnHitEffects, attack.OnHitEffects);
    }

    [Fact]
    public void AlterRangedDamage_ChangesTheBaseDamage()
    {
        LongBow bow = CreateLongBow();

        bow.AlterRangedDamage(7, _eventBag);

        Assert.Equal(53, bow.GetRangedDamage(CreateAttacker()));
    }

    [Fact]
    public void AlterRange_ChangesTheRange()
    {
        LongBow bow = CreateLongBow();

        bow.AlterRange(2, _eventBag);

        Assert.Equal(10, bow.GetRange(CreateAttacker()));
    }

    [Fact]
    public void AddOnHitEffect_And_RemoveOnHitEffect_UpdateTheOnHitEffects()
    {
        LongBow bow = CreateLongBow();
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 3);

        bow.AddOnHitEffect(onHitEffect, _eventBag);
        Assert.Equal(new OnHitEffect[] { onHitEffect }, bow.OnHitEffects);

        bow.RemoveOnHitEffect(onHitEffect, _eventBag);
        Assert.Empty(bow.OnHitEffects);
    }

    [Fact]
    public void EquippedBow_IsUsedForTheWielderRangedAttacks()
    {
        Hero attacker = CreateAttacker();
        attacker.EquipItem(CreateLongBow(), BodyPart.MainHand, _eventBag);

        Attack attack = Assert.Single(attacker.GetRangedAttacks(TestCharacters.CreateCitizen(), 4));

        Assert.Equal(AttackType.Ranged, attack.AttackType);
    }
}
