namespace ConsoleRoguelike.GameRules.Tests.Characters;

public class BaseHumanoidTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestHumanoid _humanoid = new TestHumanoid();

    [Fact]
    public void Inventory_AddHasAndRemoveItems()
    {
        Item item = TestItems.Create();

        _humanoid.AddItem(item);
        Assert.True(_humanoid.HasItem(item));
        Assert.Equal(new[] { item }, _humanoid.GetItems());

        _humanoid.RemoveItem(item);
        Assert.False(_humanoid.HasItem(item));
        Assert.Empty(_humanoid.GetItems());
    }

    [Fact]
    public void GetItems_ReturnsACopy()
    {
        _humanoid.AddItem(TestItems.Create());

        _humanoid.GetItems().Clear();

        Assert.Single(_humanoid.GetItems());
    }

    [Fact]
    public void AddItem_GoldPouch_IsConvertedToGold()
    {
        _humanoid.AddItem(new GoldPouch(Guid.NewGuid(), 35));

        Assert.Equal(35, _humanoid.Gold);
        Assert.Empty(_humanoid.GetItems());
    }

    [Fact]
    public void AlterGold_ChangesGoldAndEmitsEvent()
    {
        _humanoid.AlterGold(20, _eventBag);
        _humanoid.AlterGold(-5, _eventBag);

        Assert.Equal(15, _humanoid.Gold);
        Assert.Equal(new[] { 20, -5 }, _eventBag.Events.Cast<CharacterGoldChangedEvent>().Select(x => x.Delta));
    }

    [Fact]
    public void Bartering_IsTheBarteringStat()
    {
        _humanoid.AlterStat(CharacterStat.Bartering, 7, _eventBag);

        Assert.Equal(7f, _humanoid.Bartering);
    }

    [Fact]
    public void Bartering_IsRaisedByPersuasion()
    {
        _humanoid.AlterBonusSkill(CharacterSkill.Persuasion, 12, _eventBag);
        _humanoid.AlterStat(CharacterStat.Bartering, 3, _eventBag);

        Assert.Equal(15f, _humanoid.Bartering);
    }

    [Fact]
    public void StealthDetection_IsTheStealthDetectionStat()
    {
        _humanoid.AlterStat(CharacterStat.StealthDetection, 7.8f, _eventBag);

        Assert.Equal(7, _humanoid.StealthDetection);
    }

    [Fact]
    public void CanEquip_AlwaysReturnsTrue()
    {
        Assert.True(_humanoid.CanEquip(TestItems.Create(), BodyPart.Head));
    }

    [Fact]
    public void EquipItem_NonEquipment_Throws()
    {
        Assert.Throws<Exception>(() => _humanoid.EquipItem(TestItems.Create(), BodyPart.Head, _eventBag));
    }

    [Fact]
    public void EquipItem_IncompatibleSlot_Throws()
    {
        Assert.Throws<Exception>(() => _humanoid.EquipItem(new TestEquipment(BodyPart.Head), BodyPart.Feet, _eventBag));
        Assert.Null(_humanoid.GetEquipment(BodyPart.Feet));
    }

    [Fact]
    public void EquipItem_PlacesTheItemAppliesItsMutatorsAndEmitsEvent()
    {
        TestEquipment helmet = new TestEquipment(BodyPart.Head);
        helmet.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));

        _humanoid.EquipItem(helmet, BodyPart.Head, _eventBag);

        Assert.Same(helmet, _humanoid.GetEquipment(BodyPart.Head));
        Assert.Equal(3, _humanoid.GetStat(CharacterStat.Dodge));
        CharacterEquippedItemEvent equipped = Assert.IsType<CharacterEquippedItemEvent>(_eventBag.Events.Last());
        Assert.Same(helmet, equipped.Item);
        Assert.Equal(BodyPart.Head, equipped.BodyPart);
    }

    [Fact]
    public void EquipItem_OccupiedSlot_UnequipsThePreviousItemFirst()
    {
        TestEquipment oldHelmet = new TestEquipment(BodyPart.Head);
        oldHelmet.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        TestEquipment newHelmet = new TestEquipment(BodyPart.Head);
        _humanoid.EquipItem(oldHelmet, BodyPart.Head, _eventBag);

        _humanoid.EquipItem(newHelmet, BodyPart.Head, _eventBag);

        Assert.Same(newHelmet, _humanoid.GetEquipment(BodyPart.Head));
        Assert.Equal(0, _humanoid.GetStat(CharacterStat.Dodge));
        Assert.Same(oldHelmet, _eventBag.Events.OfType<CharacterUnequippedItemEvent>().Single().Item);
    }

    [Fact]
    public void EquipItem_DoesNotRemoveTheItemFromTheInventory()
    {
        TestEquipment helmet = new TestEquipment(BodyPart.Head);
        _humanoid.AddItem(helmet);

        _humanoid.EquipItem(helmet, BodyPart.Head, _eventBag);

        Assert.True(_humanoid.HasItem(helmet));
    }

    [Fact]
    public void UnequipItem_EmptySlot_Throws()
    {
        Assert.Throws<Exception>(() => _humanoid.UnequipItem(BodyPart.Chest, _eventBag));
    }

    [Fact]
    public void UnequipItem_EmptiesTheSlotRevertsMutatorsAndEmitsEvent()
    {
        TestEquipment helmet = new TestEquipment(BodyPart.Head);
        helmet.AddCharacterMutator(new AttributeMutator(CharacterAttribute.Strength, 2));
        _humanoid.EquipItem(helmet, BodyPart.Head, _eventBag);

        _humanoid.UnequipItem(BodyPart.Head, _eventBag);

        Assert.Null(_humanoid.GetEquipment(BodyPart.Head));
        Assert.Equal(0, _humanoid.GetAttribute(CharacterAttribute.Strength));
        CharacterUnequippedItemEvent unequipped = Assert.IsType<CharacterUnequippedItemEvent>(_eventBag.Events.Last());
        Assert.Same(helmet, unequipped.Item);
        Assert.Equal(BodyPart.Head, unequipped.BodyPart);
    }

    [Fact]
    public void LocateEquipment_ReturnsTheSlotOfAnEquippedItem()
    {
        TestEquipment ring = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        _humanoid.EquipItem(ring, BodyPart.RightFinger, _eventBag);

        Assert.Equal(BodyPart.RightFinger, _humanoid.LocateEquipment(ring));
    }

    [Fact]
    public void LocateEquipment_NotEquipped_ReturnsNull()
    {
        Assert.Null(_humanoid.LocateEquipment(new TestEquipment(BodyPart.Head)));
    }

    [Fact]
    public void GetResistance_AddsTheStatAndEveryEquippedArmor()
    {
        _humanoid.AlterStat(CharacterStat.PhysicalResistance, 5, _eventBag);
        _humanoid.EquipItem(new TestArmor(BodyPart.Head, physical: 10, magical: 2), BodyPart.Head, _eventBag);
        _humanoid.EquipItem(new TestArmor(BodyPart.Chest, physical: 20, phantasmal: 4), BodyPart.Chest, _eventBag);
        _humanoid.EquipItem(new TestEquipment(BodyPart.Feet), BodyPart.Feet, _eventBag);

        Assert.Equal(35, _humanoid.GetResistance(Resistance.Physical));
        Assert.Equal(2, _humanoid.GetResistance(Resistance.Magical));
        Assert.Equal(4, _humanoid.GetResistance(Resistance.Phantasmal));
    }

    [Fact]
    public void GetMeleeAttacks_Unarmed_ReturnsASingleWeakAttack()
    {
        TestCreature target = new TestCreature();

        Attack attack = Assert.Single(_humanoid.GetMeleeAttacks(target));

        Assert.Same(_humanoid, attack.Attacker);
        Assert.Equal(AttackType.Melee, attack.AttackType);
        Assert.Equal(DamageType.Physical, attack.DamageType);
        Assert.Equal(1, attack.Damage);
        Assert.Equal(25, _humanoid.GetMeleeAttacksCost());
    }

    [Fact]
    public void GetMeleeAttacks_OneAttackPerEquippedMeleeWeapon()
    {
        _humanoid.EquipItem(new TestMeleeWeapon(damage: 10, spCost: 40), BodyPart.MainHand, _eventBag);
        _humanoid.EquipItem(new TestMeleeWeapon(damage: 4, spCost: 15), BodyPart.OffHand, _eventBag);

        List<Attack> attacks = _humanoid.GetMeleeAttacks(new TestCreature());

        Assert.Equal(new[] { 10, 4 }, attacks.Select(x => x.Damage));
        Assert.Equal(55, _humanoid.GetMeleeAttacksCost());
    }

    [Fact]
    public void GetMeleeAttacks_OnlyRangedWeapons_FightsUnarmed()
    {
        _humanoid.EquipItem(new TestRangedWeapon(), BodyPart.MainHand, _eventBag);

        Assert.Equal(1, Assert.Single(_humanoid.GetMeleeAttacks(new TestCreature())).Damage);
        Assert.Equal(25, _humanoid.GetMeleeAttacksCost());
    }

    [Fact]
    public void GetRangedAttacks_OneAttackPerEquippedRangedWeapon()
    {
        _humanoid.EquipItem(new TestRangedWeapon(damage: 8, spCost: 30), BodyPart.MainHand, _eventBag);
        _humanoid.EquipItem(new TestMeleeWeapon(), BodyPart.OffHand, _eventBag);

        Attack attack = Assert.Single(_humanoid.GetRangedAttacks(new TestCreature()));

        Assert.Equal(8, attack.Damage);
        Assert.Equal(30, _humanoid.GetRangedAttacksCost());
    }

    [Fact]
    public void GetRangedAttacks_RangedWeaponsInBothHands_AttackWithBoth()
    {
        _humanoid.EquipItem(new TestRangedWeapon(damage: 8, spCost: 30), BodyPart.MainHand, _eventBag);
        _humanoid.EquipItem(new TestRangedWeapon(damage: 3, spCost: 10), BodyPart.OffHand, _eventBag);

        Assert.Equal(new[] { 8, 3 }, _humanoid.GetRangedAttacks(new TestCreature()).Select(x => x.Damage));
        Assert.Equal(40, _humanoid.GetRangedAttacksCost());
    }

    [Fact]
    public void GetRangedAttacks_NoRangedWeapon_ReturnsNoAttacksAtNoCost()
    {
        Assert.Empty(_humanoid.GetRangedAttacks(new TestCreature()));
        Assert.Equal(0, _humanoid.GetRangedAttacksCost());
    }

    [Fact]
    public void GetAction_IsNotImplementedForGenericHumanoids()
    {
        World world = new TestWorldBuilder().WithInhabitant(_humanoid, new Point(1, 1)).Build();

        Assert.Throws<NotImplementedException>(() => _humanoid.GetAction(world));
    }

    [Fact]
    public void Die_EmptyInventory_DoesNotReportDroppedItems()
    {
        World world = new TestWorldBuilder().WithInhabitant(_humanoid, new Point(3, 4)).Build();

        _humanoid.Die(world, _eventBag);

        Assert.Empty(_eventBag.Events.OfType<CharacterDroppedItemsEvent>());
        Assert.IsType<CharacterDiedEvent>(_eventBag.Events.Last());
        Assert.Null(world.CurrentMap.GetItemContainerAt(new Point(3, 4)));
    }

    [Fact]
    public void Die_DropsTheInventoryOnItsTile()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        _humanoid.AddItem(first);
        _humanoid.AddItem(second);
        World world = new TestWorldBuilder().WithInhabitant(_humanoid, new Point(3, 4)).Build();

        _humanoid.Die(world, _eventBag);

        Assert.Empty(_humanoid.GetItems());
        Assert.Equal(new[] { first, second }, world.CurrentMap.GetItemContainerAt(new Point(3, 4)).Items);
        CharacterDroppedItemsEvent dropped = Assert.Single(_eventBag.Events.OfType<CharacterDroppedItemsEvent>());
        Assert.Equal(new Point(3, 4), dropped.Position);
        Assert.IsType<CharacterDiedEvent>(_eventBag.Events.Last());
        Assert.False(world.CurrentMap.InhabitantExists(_humanoid));
    }

    [Fact]
    public void EquipItem_AlreadyEquippedInAnotherSlot_MovesIt()
    {
        TestEquipment ring = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        ring.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        _humanoid.EquipItem(ring, BodyPart.LeftFinger, _eventBag);

        _humanoid.EquipItem(ring, BodyPart.RightFinger, _eventBag);

        Assert.Null(_humanoid.GetEquipment(BodyPart.LeftFinger));
        Assert.Same(ring, _humanoid.GetEquipment(BodyPart.RightFinger));
        Assert.Equal(3, _humanoid.GetStat(CharacterStat.Dodge));
    }

    [Fact]
    public void EquipItem_InTheSlotItIsIn_KeepsItOnce()
    {
        TestEquipment helmet = new TestEquipment(BodyPart.Head);
        helmet.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        _humanoid.EquipItem(helmet, BodyPart.Head, _eventBag);

        _humanoid.EquipItem(helmet, BodyPart.Head, _eventBag);

        Assert.Same(helmet, _humanoid.GetEquipment(BodyPart.Head));
        Assert.Equal(3, _humanoid.GetStat(CharacterStat.Dodge));
    }

    [Fact]
    public void EquipItem_MovedToAnOccupiedSlot_UnequipsWhatWasThere()
    {
        TestEquipment moved = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        TestEquipment replaced = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        _humanoid.EquipItem(moved, BodyPart.LeftFinger, _eventBag);
        _humanoid.EquipItem(replaced, BodyPart.RightFinger, _eventBag);

        _humanoid.EquipItem(moved, BodyPart.RightFinger, _eventBag);

        Assert.Same(moved, _humanoid.GetEquipment(BodyPart.RightFinger));
        Assert.Null(_humanoid.GetEquipment(BodyPart.LeftFinger));
        Assert.Null(_humanoid.LocateEquipment(replaced));
    }

    [Fact]
    public void EquipItem_TwoHanded_UnequipsBothHandsAndIsOnlyInTheMainHand()
    {
        TestEquipment mainHand = new TestEquipment(BodyPart.MainHand, BodyPart.OffHand);
        TestEquipment offHand = new TestEquipment(BodyPart.MainHand, BodyPart.OffHand);
        _humanoid.EquipItem(mainHand, BodyPart.MainHand, _eventBag);
        _humanoid.EquipItem(offHand, BodyPart.OffHand, _eventBag);
        TestTwoHandedEquipment twoHanded = new TestTwoHandedEquipment();

        _humanoid.EquipItem(twoHanded, BodyPart.MainHand, _eventBag);

        Assert.Same(twoHanded, _humanoid.GetEquipment(BodyPart.MainHand));
        Assert.Null(_humanoid.GetEquipment(BodyPart.OffHand));
        Assert.Equal(new Item[] { mainHand, offHand }, _eventBag.Events.OfType<CharacterUnequippedItemEvent>().Select(x => x.Item));
    }

    [Theory]
    [InlineData(BodyPart.MainHand, BodyPart.OffHand)]
    [InlineData(BodyPart.OffHand, BodyPart.MainHand)]
    public void EquipItem_OneHandedWhileHoldingATwoHanded_UnequipsItAndFreesTheOtherHand(BodyPart hand, BodyPart otherHand)
    {
        TestTwoHandedEquipment twoHanded = new TestTwoHandedEquipment();
        twoHanded.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 3));
        _humanoid.EquipItem(twoHanded, BodyPart.MainHand, _eventBag);
        TestEquipment oneHanded = new TestEquipment(BodyPart.MainHand, BodyPart.OffHand);

        _humanoid.EquipItem(oneHanded, hand, _eventBag);

        Assert.Same(oneHanded, _humanoid.GetEquipment(hand));
        Assert.Null(_humanoid.GetEquipment(otherHand));
        Assert.Equal(0, _humanoid.GetStat(CharacterStat.Dodge));
    }

    [Fact]
    public void EquipItem_OffHandOnly_AlsoUnequipsATwoHanded()
    {
        _humanoid.EquipItem(new TestTwoHandedEquipment(), BodyPart.MainHand, _eventBag);
        TestEquipment shield = new TestEquipment(BodyPart.OffHand);

        _humanoid.EquipItem(shield, BodyPart.OffHand, _eventBag);

        Assert.Same(shield, _humanoid.GetEquipment(BodyPart.OffHand));
        Assert.Null(_humanoid.GetEquipment(BodyPart.MainHand));
    }

    [Fact]
    public void EquipItem_OutsideTheHands_KeepsATwoHanded()
    {
        TestTwoHandedEquipment twoHanded = new TestTwoHandedEquipment();
        _humanoid.EquipItem(twoHanded, BodyPart.MainHand, _eventBag);

        _humanoid.EquipItem(new TestEquipment(BodyPart.Head), BodyPart.Head, _eventBag);

        Assert.Same(twoHanded, _humanoid.GetEquipment(BodyPart.MainHand));
    }

    [Fact]
    public void UnequipItem_TwoHanded_FreesBothHands()
    {
        _humanoid.EquipItem(new TestTwoHandedEquipment(), BodyPart.MainHand, _eventBag);

        _humanoid.UnequipItem(BodyPart.MainHand, _eventBag);

        Assert.Empty(_humanoid.GetSlotsInTheWay(new TestTwoHandedEquipment(), BodyPart.MainHand));
        Assert.Empty(_humanoid.GetSlotsInTheWay(new TestEquipment(BodyPart.OffHand), BodyPart.OffHand));
    }
}
