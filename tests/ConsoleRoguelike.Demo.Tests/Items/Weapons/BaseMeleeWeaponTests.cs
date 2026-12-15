namespace ConsoleRoguelike.Demo.Tests.Items.Weapons;

public class BaseMeleeWeaponTests
{
    private readonly EventBag _eventBag = new EventBag();

    private static LongSword CreateLongSword(Material material = Material.Iron, int condition = 0, int quality = 0)
    {
        return new LongSword(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), material);
    }

    private Hero CreateAttacker(float meleeHit = 0, float meleeCrit = 0, float meleeAS = 0, int swordsSkill = 0)
    {
        Hero attacker = TestCharacters.CreateHero();
        if (meleeHit != 0)
            attacker.AlterStat(CharacterStat.MeleeHit, meleeHit, _eventBag);
        if (meleeCrit != 0)
            attacker.AlterStat(CharacterStat.MeleeCrit, meleeCrit, _eventBag);
        if (meleeAS != 0)
            attacker.AlterStat(CharacterStat.MeleeAS, meleeAS, _eventBag);
        if (swordsSkill != 0)
            attacker.AlterBonusSkill(CharacterSkill.Swords, swordsSkill, _eventBag);
        return attacker;
    }

    public static TheoryData<BaseMeleeWeapon, ItemCategory, CharacterSkill> CategoryWeapons => new TheoryData<BaseMeleeWeapon, ItemCategory, CharacterSkill>
    {
        { CreateLongSword(), ItemCategory.WeaponSword, CharacterSkill.Swords },
        { new BattleAxe(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), ItemCategory.WeaponAxe, CharacterSkill.Axes },
        { new Mace(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), ItemCategory.WeaponBlunt, CharacterSkill.BluntWeapons },
        { new Stiletto(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), ItemCategory.WeaponDagger, CharacterSkill.Daggers },
        // Staves are blunt weapons (confirmed as intended, docs/Architecture.md §9.2 #18).
        { new Quarterstaff(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), ItemCategory.WeaponBlunt, CharacterSkill.BluntWeapons },
    };

    [Theory]
    [MemberData(nameof(CategoryWeapons))]
    public void CategoryBase_SetsCategoryAndCombatSkill(BaseMeleeWeapon weapon, ItemCategory expectedCategory, CharacterSkill expectedSkill)
    {
        Assert.Equal(expectedCategory, weapon.Category);
        Assert.Equal(expectedSkill, weapon.CombatSkill);
    }

    [Fact]
    public void Constructor_AssignsStatsFromTheConcreteWeapon()
    {
        LongSword sword = CreateLongSword(Material.Steel);

        Assert.Equal(new[] { BodyPart.MainHand, BodyPart.OffHand }, sword.BodyParts);
        Assert.Equal(Material.Steel, sword.Material);
        Assert.Equal(1.6f, sword.Weight);
        Assert.Equal(141, sword.BaseValue);
        Assert.Empty(sword.OnHitEffects);
    }

    [Fact]
    public void Staff_CanOnlyBeWieldedInTheMainHand()
    {
        Quarterstaff staff = new Quarterstaff(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Wood);

        Assert.Equal(new[] { BodyPart.MainHand }, staff.BodyParts);
    }

    [Fact]
    public void GetHitChance_AddsMeleeHitAndCombatSkill()
    {
        Assert.Equal(30, CreateLongSword().GetHitChance(CreateAttacker(meleeHit: 10, swordsSkill: 20)));
    }

    [Fact]
    public void GetHitChance_IgnoresOtherCombatSkills()
    {
        Hero attacker = CreateAttacker(meleeHit: 10);
        attacker.AlterBonusSkill(CharacterSkill.Axes, 50, _eventBag);

        Assert.Equal(10, CreateLongSword().GetHitChance(attacker));
    }

    [Fact]
    public void GetCritChance_AddsMeleeCritAndAQuarterOfTheCombatSkill()
    {
        Assert.Equal(10, CreateLongSword().GetCritChance(CreateAttacker(meleeCrit: 5, swordsSkill: 20)));
    }

    [Theory]
    [InlineData(0, 0, 70)]
    [InlineData(100, 0, 70)]
    [InlineData(200, 0, 35)]
    [InlineData(50, 0, 140)]
    [InlineData(40, 10, 140)]
    public void GetMeleeSpCost_DividesTheBaseCostByTheAttackSpeedRatio(float meleeAS, int swordsSkill, int expected)
    {
        Assert.Equal(expected, CreateLongSword().GetMeleeSpCost(CreateAttacker(meleeAS: meleeAS, swordsSkill: swordsSkill)));
    }

    [Theory]
    [InlineData(Material.Wood, 0, 0, 20)]
    [InlineData(Material.Iron, 0, 0, 41)]
    [InlineData(Material.Steel, 0, 0, 61)]
    [InlineData(Material.Iron, 100, 100, 82)]
    public void GetMeleeDamage_AdjustsBaseDamageByConditionQualityAndMaterial(Material material, int condition, int quality, int expected)
    {
        Assert.Equal(expected, CreateLongSword(material, condition, quality).GetMeleeDamage(CreateAttacker()));
    }

    [Fact]
    public void GetMeleeAttack_BuildsAPhysicalMeleeAttackFromTheWeaponFormulas()
    {
        LongSword sword = CreateLongSword();
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 3);
        sword.AddOnHitEffect(onHitEffect);
        Hero attacker = CreateAttacker(meleeHit: 10, meleeCrit: 5, swordsSkill: 20);

        Attack attack = sword.GetMeleeAttack(attacker, TestCharacters.CreateCitizen());

        Assert.Same(attacker, attack.Attacker);
        Assert.Equal(AttackType.Melee, attack.AttackType);
        Assert.Equal(DamageType.Physical, attack.DamageType);
        Assert.Equal(41, attack.Damage);
        Assert.Equal(30, attack.HitChance);
        Assert.Equal(10, attack.CritChance);
        Assert.Equal(new OnHitEffect[] { onHitEffect }, attack.OnHitEffects);
    }

    [Fact]
    public void GetMeleeAttack_CopiesTheOnHitEffects()
    {
        LongSword sword = CreateLongSword();
        Attack attack = sword.GetMeleeAttack(CreateAttacker(), TestCharacters.CreateCitizen());

        sword.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.True, 1));

        Assert.Empty(attack.OnHitEffects);
        Assert.NotSame(sword.OnHitEffects, attack.OnHitEffects);
    }

    [Fact]
    public void AlterMeleeDamage_ChangesTheBaseDamage()
    {
        LongSword sword = CreateLongSword();

        sword.AlterMeleeDamage(9, _eventBag);

        Assert.Equal(50, sword.GetMeleeDamage(CreateAttacker()));
    }

    [Fact]
    public void AddOnHitEffect_And_RemoveOnHitEffect_UpdateTheOnHitEffects()
    {
        LongSword sword = CreateLongSword();
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 3);

        sword.AddOnHitEffect(onHitEffect);
        Assert.Equal(new OnHitEffect[] { onHitEffect }, sword.OnHitEffects);

        sword.RemoveOnHitEffect(onHitEffect);
        Assert.Empty(sword.OnHitEffects);
    }

    [Fact]
    public void EquippedWeapon_IsUsedForTheWielderMeleeAttacks()
    {
        Hero attacker = CreateAttacker();
        LongSword sword = CreateLongSword();
        attacker.EquipItem(sword, BodyPart.MainHand, _eventBag);

        List<Attack> attacks = attacker.GetMeleeAttacks(TestCharacters.CreateCitizen());

        Attack attack = Assert.Single(attacks);
        Assert.Equal(41, attack.Damage);
        Assert.Equal(70, attacker.GetMeleeAttacksCost());
    }
}
