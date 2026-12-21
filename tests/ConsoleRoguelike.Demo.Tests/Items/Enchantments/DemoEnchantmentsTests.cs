namespace ConsoleRoguelike.Demo.Tests.Items.Enchantments;

/// <summary>
/// Covers <see cref="BaseItemEnchantment"/> and the Demo enchantments.
/// </summary>
public class DemoEnchantmentsTests
{
    private static LongSword CreateSword() => new LongSword(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
    private static LongBow CreateBow() => new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
    private static Platemail CreateHeavyArmor() => new Platemail(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
    private static Vest CreateLightArmor() => new Vest(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather);
    private static Ring CreateJewelry() => new Ring(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
    private static Apple CreateFood() => new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));

    public static TheoryData<BaseItemEnchantment, ItemRarity, float> EnchantmentRarities => new TheoryData<BaseItemEnchantment, ItemRarity, float>
    {
        { new ArcanistEnchantment(), ItemRarity.Uncommon, 1.25f },
        { new GildedEnchantment(), ItemRarity.Uncommon, 2.5f },
        { new WardingEnchantment(), ItemRarity.Rare, 1.33f },
        { new ArchmageEnchantment(), ItemRarity.Epic, 2f },
        { new ScoutingEnchantment(), ItemRarity.Uncommon, 1.25f },
    };

    [Theory]
    [MemberData(nameof(EnchantmentRarities))]
    public void Enchantment_HasItsRarityAndValueModifier(BaseItemEnchantment enchantment, ItemRarity expectedRarity, float expectedModifier)
    {
        Assert.Equal(expectedRarity, enchantment.Rarity);
        Assert.Equal(expectedModifier, enchantment.ValueModifier);
    }

    public static TheoryData<BaseItemEnchantment, Item, bool> ApplicabilityMatrix => new TheoryData<BaseItemEnchantment, Item, bool>
    {
        { new ArcanistEnchantment(), CreateSword(), true },
        { new ArcanistEnchantment(), CreateBow(), true },
        { new ArcanistEnchantment(), CreateHeavyArmor(), false },
        { new ArcanistEnchantment(), CreateJewelry(), false },
        { new ArcanistEnchantment(), CreateFood(), false },
        { new GildedEnchantment(), CreateSword(), true },
        { new GildedEnchantment(), CreateBow(), true },
        { new GildedEnchantment(), CreateHeavyArmor(), true },
        { new GildedEnchantment(), CreateLightArmor(), true },
        { new GildedEnchantment(), CreateJewelry(), true },
        { new GildedEnchantment(), CreateFood(), false },
        { new WardingEnchantment(), CreateHeavyArmor(), true },
        { new WardingEnchantment(), CreateLightArmor(), true },
        { new WardingEnchantment(), CreateJewelry(), true },
        { new WardingEnchantment(), CreateSword(), false },
        { new WardingEnchantment(), CreateFood(), false },
        { new ArchmageEnchantment(), CreateHeavyArmor(), true },
        { new ArchmageEnchantment(), CreateLightArmor(), true },
        { new ArchmageEnchantment(), CreateJewelry(), false },
        { new ArchmageEnchantment(), CreateSword(), false },
        { new ArchmageEnchantment(), CreateFood(), false },
        { new ScoutingEnchantment(), CreateSword(), true },
        { new ScoutingEnchantment(), CreateBow(), true },
        { new ScoutingEnchantment(), CreateHeavyArmor(), true },
        { new ScoutingEnchantment(), CreateLightArmor(), true },
        { new ScoutingEnchantment(), CreateJewelry(), true },
        { new ScoutingEnchantment(), CreateFood(), false },
    };

    [Theory]
    [MemberData(nameof(ApplicabilityMatrix))]
    public void CanBeAppliedTo_DependsOnTheItemKind(BaseItemEnchantment enchantment, Item item, bool expected)
    {
        Assert.Equal(expected, enchantment.CanBeAppliedTo(item));
    }

    [Fact]
    public void Arcanist_RaisesValueAndAddsMagicalOnHitDamage()
    {
        LongSword sword = CreateSword();

        sword.SetEnchantment(new ArcanistEnchantment());

        Assert.Equal(94 + 23, sword.BaseValue);
        DealDamageOnHitEffect onHitEffect = Assert.IsType<DealDamageOnHitEffect>(Assert.Single(sword.OnHitEffects));
        Assert.Equal(DamageType.Magical, onHitEffect.DamageType);
        Assert.Equal(7, onHitEffect.Damage);
        Assert.Equal(ItemRarity.Uncommon, sword.Rarity);
    }

    [Fact]
    public void Gilded_OnlyRaisesValue()
    {
        LongSword sword = CreateSword();

        var intrinsic = sword.CharacterMutators.ToList();
        sword.SetEnchantment(new GildedEnchantment());

        Assert.Equal(94 + 141, sword.BaseValue);
        Assert.Empty(sword.OnHitEffects);
        Assert.Equal(intrinsic, sword.CharacterMutators);
    }

    [Fact]
    public void Warding_RaisesValueAndAddsMagicalAndPhantasmalResistance()
    {
        Platemail platemail = CreateHeavyArmor();

        platemail.SetEnchantment(new WardingEnchantment());

        Assert.Equal(250 + 82, platemail.BaseValue);
        Assert.Collection(platemail.CharacterMutators.Skip(3),
                          x => AssertStatMutator(x, CharacterStat.MagicalResistance, 10),
                          x => AssertStatMutator(x, CharacterStat.PhantasmalResistance, 10));
    }

    [Fact]
    public void Archmage_RaisesValueAndAddsEverySpellpower()
    {
        Vest vest = CreateLightArmor();

        vest.SetEnchantment(new ArchmageEnchantment());

        Assert.Equal(200, vest.BaseValue);
        Assert.Collection(vest.CharacterMutators.Skip(3),
                          x => AssertStatMutator(x, CharacterStat.RedSpellpower, 15),
                          x => AssertStatMutator(x, CharacterStat.GreenSpellpower, 15),
                          x => AssertStatMutator(x, CharacterStat.BlackSpellpower, 15),
                          x => AssertStatMutator(x, CharacterStat.BlueSpellpower, 15));
    }

    [Fact]
    public void Scouting_RaisesValueAndGrantsVisionRangeWhileEquipped()
    {
        Hero wearer = TestCharacters.CreateHero();
        int visionRange = wearer.VisionRange;
        LongSword sword = CreateSword();

        sword.SetEnchantment(new ScoutingEnchantment());

        Assert.Equal(94 + 23, sword.BaseValue);
        AssertStatMutator(sword.CharacterMutators.Last(), CharacterStat.VisionRange, 1);

        wearer.EquipItem(sword, BodyPart.MainHand, new EventBag());
        Assert.Equal(visionRange + 1, wearer.VisionRange);

        wearer.UnequipItem(BodyPart.MainHand, new EventBag());
        Assert.Equal(visionRange, wearer.VisionRange);
    }

    [Fact]
    public void EnchantedArmor_GrantsItsBonusesWhileEquipped()
    {
        Hero wearer = TestCharacters.CreateHero();
        Platemail platemail = CreateHeavyArmor();
        platemail.SetEnchantment(new WardingEnchantment());

        wearer.EquipItem(platemail, BodyPart.Chest, new EventBag());
        Assert.Equal(10, wearer.GetStat(CharacterStat.MagicalResistance));
        Assert.Equal(10, wearer.GetResistance(Resistance.Magical));

        wearer.UnequipItem(BodyPart.Chest, new EventBag());
        Assert.Equal(0, wearer.GetStat(CharacterStat.MagicalResistance));
    }

    [Fact]
    public void EnchantedWeapon_AttacksCarryTheOnHitEffect()
    {
        LongSword sword = CreateSword();
        sword.SetEnchantment(new ArcanistEnchantment());

        Attack attack = sword.GetMeleeAttack(TestCharacters.CreateHero(), TestCharacters.CreateCitizen());

        Assert.IsType<DealDamageOnHitEffect>(Assert.Single(attack.OnHitEffects));
    }

    [Fact]
    public void SetEnchantment_NotApplicable_Throws()
    {
        Assert.Throws<InvalidEnchantmentException>(() => CreateSword().SetEnchantment(new WardingEnchantment()));
    }

    private static void AssertStatMutator(CharacterMutator mutator, CharacterStat expectedStat, int expectedValue)
    {
        StatMutator statMutator = Assert.IsType<StatMutator>(mutator);
        Assert.Equal(expectedStat, statMutator.Stat);
        Assert.Equal(expectedValue, statMutator.Value);
    }
}
