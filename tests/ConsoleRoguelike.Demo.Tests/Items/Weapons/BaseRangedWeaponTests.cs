namespace ConsoleRoguelike.Demo.Tests.Items.Weapons;

public class BaseRangedWeaponTests
{
    private readonly EventBag _eventBag = new EventBag();

    private static LongBow CreateLongBow(Material material = Material.Iron, int condition = 0, int quality = 0)
    {
        return new LongBow(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), material);
    }

    private Hero CreateAttacker(float rangedHit = 0, float rangedCrit = 0, float rangedAS = 0, int bowsSkill = 0)
    {
        Hero attacker = TestCharacters.CreateHero();
        if (rangedHit != 0)
            attacker.AlterStat(CharacterStat.RangedHit, rangedHit, _eventBag);
        if (rangedCrit != 0)
            attacker.AlterStat(CharacterStat.RangedCrit, rangedCrit, _eventBag);
        if (rangedAS != 0)
            attacker.AlterStat(CharacterStat.RangedAS, rangedAS, _eventBag);
        if (bowsSkill != 0)
            attacker.AlterBonusSkill(CharacterSkill.Bows, bowsSkill, _eventBag);
        return attacker;
    }

    [Fact]
    public void Bow_SetsCategoryCombatSkillAndBodyParts()
    {
        LongBow bow = CreateLongBow();

        Assert.Equal(ItemCategory.WeaponBow, bow.Category);
        Assert.Equal(CharacterSkill.Bows, bow.CombatSkill);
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
        Assert.Equal(new[] { BodyPart.MainHand }, crossbow.BodyParts);
    }

    [Fact]
    public void Bow_DamageAndRangeAreNotSwapped()
    {
        LongBow bow = CreateLongBow();
        Hero attacker = CreateAttacker();

        Assert.Equal(43, bow.GetRangedDamage(attacker));
        Assert.Equal(8, bow.GetRange(attacker));
    }

    [Fact]
    public void Crossbow_DamageAndRangeAreNotSwapped()
    {
        HandCrossbow crossbow = new HandCrossbow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        Hero attacker = CreateAttacker();

        Assert.Equal(30, crossbow.GetRangedDamage(attacker));
        Assert.Equal(6, crossbow.GetRange(attacker));
    }

    [Theory]
    [InlineData(Material.Wood, 0, 0, 21)]
    [InlineData(Material.Iron, 0, 0, 43)]
    [InlineData(Material.Steel, 0, 0, 64)]
    [InlineData(Material.Iron, 100, 100, 86)]
    public void GetRangedDamage_AdjustsBaseDamageByConditionQualityAndMaterial(Material material, int condition, int quality, int expected)
    {
        Assert.Equal(expected, CreateLongBow(material, condition, quality).GetRangedDamage(CreateAttacker()));
    }

    [Fact]
    public void GetHitChance_AddsRangedHitAndCombatSkill()
    {
        Assert.Equal(30, CreateLongBow().GetHitChance(CreateAttacker(rangedHit: 10, bowsSkill: 20)));
    }

    [Fact]
    public void GetCritChance_AddsRangedCritAndAQuarterOfTheCombatSkill()
    {
        Assert.Equal(10, CreateLongBow().GetCritChance(CreateAttacker(rangedCrit: 5, bowsSkill: 20)));
    }

    [Theory]
    [InlineData(0, 0, 100)]
    [InlineData(100, 0, 100)]
    [InlineData(200, 0, 50)]
    [InlineData(50, 0, 200)]
    [InlineData(40, 10, 200)]
    [InlineData(25, 0, 400)]
    public void GetRangedSpCost_DividesTheBaseCostByTheAttackSpeedRatio(float rangedAS, int bowsSkill, int expected)
    {
        Assert.Equal(expected, CreateLongBow().GetRangedSpCost(CreateAttacker(rangedAS: rangedAS, bowsSkill: bowsSkill)));
    }

    [Fact]
    public void GetRangedAttack_BuildsAPhysicalRangedAttackFromTheWeaponFormulas()
    {
        LongBow bow = CreateLongBow();
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 3);
        bow.AddOnHitEffect(onHitEffect, _eventBag);
        Hero attacker = CreateAttacker(rangedHit: 10, rangedCrit: 5, bowsSkill: 20);

        Attack attack = bow.GetRangedAttack(attacker, TestCharacters.CreateCitizen());

        Assert.Same(attacker, attack.Attacker);
        Assert.Equal(AttackType.Ranged, attack.AttackType);
        Assert.Equal(DamageType.Physical, attack.DamageType);
        Assert.Equal(43, attack.Damage);
        Assert.Equal(30, attack.HitChance);
        Assert.Equal(10, attack.CritChance);
        Assert.Equal(new OnHitEffect[] { onHitEffect }, attack.OnHitEffects);
        Assert.NotSame(bow.OnHitEffects, attack.OnHitEffects);
    }

    [Fact]
    public void AlterRangedDamage_ChangesTheBaseDamage()
    {
        LongBow bow = CreateLongBow();

        bow.AlterRangedDamage(7, _eventBag);

        Assert.Equal(50, bow.GetRangedDamage(CreateAttacker()));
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
        Hero attacker = CreateAttacker(rangedAS: 200);
        attacker.EquipItem(CreateLongBow(), BodyPart.MainHand, _eventBag);

        Attack attack = Assert.Single(attacker.GetRangedAttacks(TestCharacters.CreateCitizen()));

        Assert.Equal(AttackType.Ranged, attack.AttackType);
        Assert.Equal(50, attacker.GetRangedAttacksCost());
    }
}
